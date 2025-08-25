using System;

namespace TP1Delegates
{
    public class ExercicioDois
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("AÇÕES MULTILÍNGUES COM ACTION<STRING>");

            // Declarando o delegate Action para exibir mensagens
            Action<string> showWelcomeMessage;

            Console.WriteLine("Escolha o idioma para a mensagem de boas-vindas:");
            Console.WriteLine("1 - Português");
            Console.WriteLine("2 - Inglês");
            Console.WriteLine("3 - Espanhol");
            Console.Write("\nDigite o número da opção desejada: ");
            string choice = Console.ReadLine() ?? "1";
            switch (choice)
            {
                case "1":
                    showWelcomeMessage = ShowPortugueseMessage;
                    break;
                case "2":
                    showWelcomeMessage = ShowEnglishMessage;
                    break;
                case "3":
                    showWelcomeMessage = ShowSpanishMessage;
                    break;
                default:
                    Console.WriteLine("Opção inválida! Utilizando idioma padrão (Português)");
                    showWelcomeMessage = ShowPortugueseMessage;
                    break;
            }

            Console.Write("\nDigite seu nome: ");
            string userName = Console.ReadLine() ?? "Visitante";

            // Utiliza o delegate para exibir a mensagem no idioma escolhido
            Console.WriteLine();
            showWelcomeMessage(userName);
        }

        // Métodos que serão encapsulados pelo delegate Action<string>
        static void ShowPortugueseMessage(string name)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Olá, {name}! Seja bem-vindo(a) ao nosso sistema.");
            Console.WriteLine("Estamos felizes em tê-lo(a) conosco.");
            Console.WriteLine("Se precisar de ajuda, é só nos informar.");
            Console.ResetColor();
        }

        static void ShowEnglishMessage(string name)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Hello, {name}! Welcome to our system.");
            Console.WriteLine("We are happy to have you with us.");
            Console.WriteLine("If you need any help, just let us know.");
            Console.ResetColor();
        }

        static void ShowSpanishMessage(string name)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"¡Hola, {name}! Bienvenido(a) a nuestro sistema.");
            Console.WriteLine("Estamos felices de tenerte con nosotros.");
            Console.WriteLine("Si necesitas ayuda, solo háganoslo saber.");
            Console.ResetColor();
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"  EXERCÍCIO 2: {titulo.PadRight(36)}");
            Console.WriteLine("\n");
        }
    }
}