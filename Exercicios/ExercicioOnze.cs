using System;

namespace TP1Delegates
{
    public class ExercicioOnze
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("MANIPULAÇÃO DE STRINGS COM DELEGATES");

            Console.Write("Digite seu nome: ");
            string firstName = Console.ReadLine() ?? string.Empty;

            Console.Write("Digite seu sobrenome: ");
            string lastName = Console.ReadLine() ?? string.Empty;

            Func<string, string, string> concatenateNames = (first, last) => $"{first} {last}";
            Func<string, string> toUpperCase = text => text.ToUpper();
            Func<string, string> removeWhitespace = text => text.Replace(" ", "");

            string fullName = concatenateNames(firstName, lastName);
            Console.WriteLine($"\nPasso 1 - Concatenação: \"{fullName}\"");

            string upperCaseName = toUpperCase(fullName);
            Console.WriteLine($"Passo 2 - Conversão para maiúsculas: \"{upperCaseName}\"");

            string noSpacesName = removeWhitespace(upperCaseName);
            Console.WriteLine($"Passo 3 - Remoção de espaços: \"{noSpacesName}\"");

            Func<string, string, string> processFullName = (first, last) =>
                removeWhitespace(toUpperCase(concatenateNames(first, last)));

            string result = processFullName(firstName, lastName);
            Console.WriteLine($"\nResultado da composição de funções: \"{result}\"");

            Console.WriteLine("\nExecutando processamento passo a passo com Action<string>:");
            string processingResult = fullName;

            Action<string>[] processors = new Action<string>[]
            {
                s => Console.WriteLine($"Valor original: \"{s}\""),
                s => Console.WriteLine($"Após maiúsculas: \"{s.ToUpper()}\""),
                s => Console.WriteLine($"Após remover espaços: \"{s.Replace(" ", "")}\"")
            };

            Action<string>? processStepByStep = null;
            foreach (var processor in processors)
            {
                processStepByStep += processor;
            }

            processStepByStep?.Invoke(processingResult);
        }

        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"EXERCÍCIO 11: {titulo.PadRight(35)}");
            Console.WriteLine("\n");
        }
    }
}
