using System;
using System.IO;

namespace TP1Delegates
{
    public class ExercicioSeis
    {
        // Classe Logger encapsulada dentro da classe do exercício
        public class Logger
        {
            // Nome do arquivo de log
            private const string LOG_FILE_PATH = "application.log";

            // Método para registrar no console
            public void LogToConsole(string message)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"[CONSOLE] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                Console.ResetColor();
            }

            // Método para registrar em arquivo
            public void LogToFile(string message)
            {
                try
                {
                    string logEntry = $"[FILE] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

                    // Append ao arquivo de log
                    using (StreamWriter writer = File.AppendText(LOG_FILE_PATH))
                    {
                        writer.WriteLine(logEntry);
                    }

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Log gravado em arquivo: {LOG_FILE_PATH}");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Erro ao gravar log em arquivo: {ex.Message}");
                    Console.ResetColor();
                }
            }

            // Método para simular registro em banco de dados
            public void LogToDatabase(string message)
            {
                // Simulação de conexão e gravação em banco de dados
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[DATABASE] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                Console.WriteLine("Simulação: Log armazenado na tabela 'ApplicationLogs' do banco de dados.");
                Console.ResetColor();

                // Simulação de delay na operação de banco de dados
                System.Threading.Thread.Sleep(300);
            }
        }

        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("SISTEMA DE REGISTRO COM MULTICAST DELEGATE");

            // Criando a instância do logger
            var logger = new Logger();

            // Criando o delegate multicast
            Action<string>? logMessage = null;

            // Menu para configurar os destinos de log
            ConfigureLogDestinations(ref logMessage, logger);

            // Menu para registrar mensagens
            LogMessages(logMessage);
        }

        static void ConfigureLogDestinations(ref Action<string>? logDelegate, Logger logger)
        {
            Console.WriteLine("\nSelecione os destinos para o registro de logs:");
            Console.WriteLine("1 - Console");
            Console.WriteLine("2 - Arquivo");
            Console.WriteLine("3 - Banco de Dados");
            Console.WriteLine("4 - Todos os destinos");
            Console.Write("Digite os números das opções desejadas (ex: 124): ");

            string? options = Console.ReadLine();

            // Adiciona os métodos ao delegate multicast conforme seleção
            if (options?.Contains("1") == true || options?.Contains("4") == true)
            {
                logDelegate += logger.LogToConsole;
                Console.WriteLine("Console adicionado como destino de log.");
            }

            if (options?.Contains("2") == true || options?.Contains("4") == true)
            {
                logDelegate += logger.LogToFile;
                Console.WriteLine("Arquivo adicionado como destino de log.");
            }

            if (options?.Contains("3") == true || options?.Contains("4") == true)
            {
                logDelegate += logger.LogToDatabase;
                Console.WriteLine("Banco de dados adicionado como destino de log.");
            }

            // Verifica se pelo menos um destino foi selecionado
            if (logDelegate == null)
            {
                Console.WriteLine("Nenhum destino selecionado. Usando console como padrão.");
                logDelegate = logger.LogToConsole;
            }
        }

        static void LogMessages(Action<string>? logDelegate)
        {
            if (logDelegate == null)
            {
                Console.WriteLine("Erro: Nenhum destino de log configurado!");
                return;
            }

            while (true)
            {
                Console.WriteLine("\n--- Menu de Registro de Logs ---");
                Console.WriteLine("1 - Registrar mensagem informativa");
                Console.WriteLine("2 - Registrar mensagem de aviso");
                Console.WriteLine("3 - Registrar mensagem de erro");
                Console.WriteLine("0 - Voltar ao menu principal");
                Console.Write("Opção: ");

                string? option = Console.ReadLine();

                if (option == "0")
                    break;

                string message = "";

                switch (option)
                {
                    case "1":
                        Console.Write("Digite a mensagem informativa: ");
                        message = $"INFO: {Console.ReadLine()}";
                        break;
                    case "2":
                        Console.Write("Digite a mensagem de aviso: ");
                        message = $"WARNING: {Console.ReadLine()}";
                        break;
                    case "3":
                        Console.Write("Digite a mensagem de erro: ");
                        message = $"ERROR: {Console.ReadLine()}";
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        continue;
                }

                Console.WriteLine("\nEnviando log para todos os destinos configurados...\n");

                // Invoca o delegate multicast para enviar a mensagem para todos os destinos
                logDelegate(message);
            }
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"EXERCÍCIO 6: {titulo.PadRight(36)}");
            Console.WriteLine("\n");
        }
    }
}