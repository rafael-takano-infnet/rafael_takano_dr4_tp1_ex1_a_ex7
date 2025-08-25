using System;
using System.IO;

namespace TP1Delegates
{
    public class ExercicioSete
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
            ExibirCabecalho("INVOCAÇÃO ROBUSTA DE DELEGATES");

            // Criando a instância do logger
            var logger = new Logger();

            // Criando o delegate multicast (inicialmente null)
            Action<string>? logDelegate = null;

            // Menu para testar a robustez
            TestRobustDelegateInvocation(logDelegate, logger);
        }

        static void TestRobustDelegateInvocation(Action<string>? logDelegate, Logger logger)
        {
            while (true)
            {
                Console.WriteLine("\n--- Menu de Teste de Robustez ---");
                Console.WriteLine("1 - Invocar delegate vazio (deve ser seguro)");
                Console.WriteLine("2 - Adicionar destino: Console");
                Console.WriteLine("3 - Adicionar destino: Arquivo");
                Console.WriteLine("4 - Adicionar destino: Banco de Dados");
                Console.WriteLine("5 - Remover todos os destinos");
                Console.WriteLine("6 - Registrar mensagem (usando invocação robusta)");
                Console.WriteLine("0 - Voltar ao menu principal");
                Console.Write("Opção: ");

                string? option = Console.ReadLine();

                if (option == "0")
                    break;

                switch (option)
                {
                    case "1":
                        Console.WriteLine("\nTentando invocar um delegate vazio...");
                        // Usando o operador de condição nula para invocação segura
                        logDelegate?.Invoke("Teste de invocação em delegate vazio");
                        Console.WriteLine("Nenhuma exceção foi lançada! A invocação foi segura.");
                        break;

                    case "2":
                        logDelegate += logger.LogToConsole;
                        Console.WriteLine("Console adicionado como destino de log.");
                        break;

                    case "3":
                        logDelegate += logger.LogToFile;
                        Console.WriteLine("Arquivo adicionado como destino de log.");
                        break;

                    case "4":
                        logDelegate += logger.LogToDatabase;
                        Console.WriteLine("Banco de dados adicionado como destino de log.");
                        break;

                    case "5":
                        logDelegate = null;
                        Console.WriteLine("Todos os destinos de log foram removidos.");
                        break;

                    case "6":
                        Console.Write("\nDigite a mensagem para registrar: ");
                        string? message = Console.ReadLine() ?? "";

                        Console.WriteLine("\nInvocando o delegate de forma robusta...");

                        // Usando o operador de condição nula para invocação segura
                        logDelegate?.Invoke(message);

                        if (logDelegate == null)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Aviso: Nenhum destino de log configurado! A mensagem não foi registrada.");
                            Console.ResetColor();
                        }
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                // Exibe o status atual do delegate
                Console.WriteLine("\nStatus atual do delegate:");
                if (logDelegate == null)
                {
                    Console.WriteLine("O delegate está vazio (não possui métodos registrados).");
                }
                else
                {
                    // Obtém a lista de métodos no delegate
                    var invocationList = logDelegate.GetInvocationList();
                    Console.WriteLine($"O delegate possui {invocationList.Length} método(s) registrado(s):");

                    for (int i = 0; i < invocationList.Length; i++)
                    {
                        var method = invocationList[i].Method;
                        Console.WriteLine($"  {i + 1}. {method.Name}");
                    }
                }
            }
        }

        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"EXERCÍCIO 7: {titulo.PadRight(36)}");
            Console.WriteLine("\n");
        }
    }
}