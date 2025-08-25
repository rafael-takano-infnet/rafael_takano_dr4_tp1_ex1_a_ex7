using System;
using System.Text;
using TP1Delegates;

namespace TP1Delegates
{
    class Program
    {
        static void Main(string[] args)
        {
            // Define a codificação de saída do console para utf-8
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("");
                Console.WriteLine(" TP1 - DELEGATES, EVENTS E RAZOR PAGES");
                Console.WriteLine("");
                Console.WriteLine("  Selecione um exercício:");
                Console.WriteLine("");
                Console.WriteLine("  [1]  Delegate Personalizado para Descontos");
                Console.WriteLine("  [2]  Ações Multilíngues com Action<string>");
                Console.WriteLine("  [3]  Cálculo de Área Utilizando Func");
                Console.WriteLine("  [4]  Monitoramento de Temperatura com Evento");
                Console.WriteLine("  [5]  Notificação de Conclusão de Download");
                Console.WriteLine("  [6]  Sistema de Registro com Multicast Delegate");
                Console.WriteLine("  [7]  Invocação Robusta de Delegates");
                Console.WriteLine("  [11] Manipulação de Strings com Delegates");
                Console.WriteLine("  [0]  Sair");
                Console.WriteLine("");

                Console.Write("\nOpção: ");
                string opcao = Console.ReadLine() ?? "0";

                switch (opcao)
                {
                    case "0":
                        Console.WriteLine("\nEncerrando o programa...");
                        return;

                        return; 

                    case "1":
                        ExercicioUm.Executar();
                        break;

                    case "2":
                        ExercicioDois.Executar();
                        break;

                    case "3":
                        ExercicioTres.Executar();
                        break;

                    case "4":
                        ExercicioQuatro.Executar();
                        break;

                    case "5":
                        ExercicioCinco.Executar();
                        break;

                    case "6":
                        ExercicioSeis.Executar();
                        break;

                    case "7":
                        ExercicioSete.Executar();
                        break;

                    case "11":
                        ExercicioOnze.Executar();
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                if (opcao != "0")
                {
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                }
            }
        }
    }
}
