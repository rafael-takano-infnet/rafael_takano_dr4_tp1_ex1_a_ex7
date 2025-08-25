using System;
using System.Threading;

namespace TP1Delegates
{
    public class ExercicioQuatro
    {
        public class TemperatureEventArgs : EventArgs
        {
            public double Temperature { get; }
            public DateTime Timestamp { get; }

            public TemperatureEventArgs(double temperature)
            {
                Temperature = temperature;
                Timestamp = DateTime.Now;
            }
        }

        public class TemperatureSensor
        {
            // Definindo o evento para temperatura excedida com inicialização para evitar nulos
            public event EventHandler<TemperatureEventArgs>? TemperatureExceeded;

            // Temperatura limite para acionar o alarme
            private const double THRESHOLD = 100.0;

            // Método para simular a leitura do sensor
            public void ReadTemperature(double temperature)
            {
                Console.WriteLine($"Leitura atual: {temperature}°C");

                // Verifica se a temperatura ultrapassou o limite
                if (temperature > THRESHOLD)
                {
                    // Dispara o evento se houver handlers registrados
                    OnTemperatureExceeded(new TemperatureEventArgs(temperature));
                }
            }

            // Método protegido para disparar o evento
            protected virtual void OnTemperatureExceeded(TemperatureEventArgs e)
            {
                // Invoca o evento de forma thread-safe
                TemperatureExceeded?.Invoke(this, e);
            }
        }

        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("MONITORAMENTO DE TEMPERATURA COM EVENTO");

            Console.WriteLine($"Limite de segurança: 100°C\n");

            // Cria uma instância do sensor
            var sensor = new TemperatureSensor();

            // Registra o manipulador para o evento de temperatura excedida
            sensor.TemperatureExceeded += TemperatureAlarmHandler;

            // Loop para simular leituras de temperatura
            bool continueReading = true;
            while (continueReading)
            {
                Console.Write("Digite a temperatura atual (ou 'sair' para encerrar): ");
                string? input = Console.ReadLine();

                if (input?.ToLower() == "sair")
                {
                    continueReading = false;
                }
                else if (double.TryParse(input, out double temperature))
                {
                    sensor.ReadTemperature(temperature);
                    Thread.Sleep(500);
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Por favor, digite um valor numérico.");
                }

                Console.WriteLine();
            }
        }

        // evento de temperatura excedida
        static void TemperatureAlarmHandler(object? sender, TemperatureEventArgs e)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("******** ALERTA DE TEMPERATURA ********");
            Console.WriteLine($"PERIGO! Temperatura crítica detectada: {e.Temperature}°C");
            Console.WriteLine($"Horário do alerta: {e.Timestamp:HH:mm:ss}");
            Console.WriteLine("Verifique o sistema urgente!");
            Console.WriteLine("*******************************************");
            Console.ResetColor();
            Console.WriteLine();
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"EXERCÍCIO 4: {titulo.PadRight(36)}");
            Console.WriteLine("\n");
        }
    }
}