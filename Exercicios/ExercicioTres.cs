using System;

namespace TP1Delegates
{
    public class ExercicioTres
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("CÁLCULO DE ÁREA UTILIZANDO FUNC");

            // Definindo o delegate Func para cálculo de área
            Func<double, double, double> calculateArea = (width, height) => width * height;

            try
            {
                // Solicita as dimensões do retângulo ao usuário
                Console.Write("Informe a base do retângulo: ");
                double width = Convert.ToDouble(Console.ReadLine());

                Console.Write("Informe a altura do retângulo: ");
                double height = Convert.ToDouble(Console.ReadLine());

                // Verifica se os valores são válidos
                if (width <= 0 || height <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nErro: As dimensões devem ser maiores que zero!");
                    Console.ResetColor();
                    return;
                }

                // Utiliza o delegate Func para calcular a área
                double area = calculateArea(width, height);

                // Exibe o resultado
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nResultado do cálculo:");
                Console.WriteLine($"Base: {width} unidades");
                Console.WriteLine($"Altura: {height} unidades");
                Console.WriteLine($"Área do retângulo: {area} unidades quadradas");
                Console.ResetColor();
            }
            catch (FormatException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nErro: Por favor, insira valores numéricos válidos.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nOcorreu um erro: {ex.Message}");
                Console.ResetColor();
            }
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"EXERCÍCIO 3: {titulo.PadRight(36)}");
            Console.WriteLine("\n");
        }
    }
}