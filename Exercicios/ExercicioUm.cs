using System;

namespace TP1Delegates
{
    // Definindo o delegate personalizado para cálculo de desconto
    public delegate decimal CalculateDiscount(decimal originalPrice);

    public class ExercicioUm
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("DELEGATE PERSONALIZADO PARA DESCONTOS");

            // Solicita ao usuário o preço original do produto
            Console.Write("Informe o preço original do produto: R$ ");
            if (decimal.TryParse(Console.ReadLine(), out decimal originalPrice))
            {
                // Cria uma instância do delegate apontando para o método que calcula 10% de desconto
                CalculateDiscount discountCalculator = ApplyTenPercentDiscount;

                // Utiliza o delegate para calcular o preço com desconto
                decimal finalPrice = discountCalculator(originalPrice);

                // Exibe o resultado ao usuário
                Console.WriteLine($"\nPreço original: R$ {originalPrice:F2}");
                Console.WriteLine($"Preço com 10% de desconto: R$ {finalPrice:F2}");
                Console.WriteLine($"Você economizou: R$ {originalPrice - finalPrice:F2}");
            }
            else
            {
                Console.WriteLine("\nValor inválido! Digite um número decimal válido.");
            }
        }

        // Método compatível com o delegate CalculateDiscount
        static decimal ApplyTenPercentDiscount(decimal price)
        {
            const decimal discountRate = 0.10m; // 10% de desconto
            return price - (price * discountRate);
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"EXERCÍCIO 1: {titulo.PadRight(36)}");
            Console.WriteLine("\n");
        }
    }
}