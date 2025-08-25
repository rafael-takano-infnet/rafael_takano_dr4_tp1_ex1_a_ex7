using System;
using System.Threading;

namespace TP1Delegates
{
    public class ExercicioCinco
    {
        // Argumentos do evento de download concluído
        public class DownloadCompletedEventArgs : EventArgs
        {
            public string FileName { get; }
            public long FileSize { get; }
            public TimeSpan DownloadTime { get; }

            public DownloadCompletedEventArgs(string fileName, long fileSize, TimeSpan downloadTime)
            {
                FileName = fileName;
                FileSize = fileSize;
                DownloadTime = downloadTime;
            }
        }

        // Classe gerenciadora de downloads
        public class DownloadManager
        {
            // Evento que será disparado quando o download for concluído
            public event EventHandler<DownloadCompletedEventArgs>? DownloadCompleted;

            // Método para simular o download de um arquivo
            public void DownloadFile(string fileName, long fileSize)
            {
                Console.WriteLine($"Iniciando download de: {fileName}");
                Console.WriteLine($"Tamanho do arquivo: {FormatFileSize(fileSize)}");

                // Calcula o tempo de download baseado no tamanho do arquivo (simulação)
                int downloadTimeMs = (int)(fileSize / 1024 / 10); // 10MB/s de velocidade simulada

                // Garante um tempo mínimo e máximo para a simulação
                downloadTimeMs = Math.Max(1000, Math.Min(downloadTimeMs, 10000));

                // Mostra o progresso do download
                for (int i = 0; i <= 100; i += 10)
                {
                    Console.Write($"\rProgresso: {i}% ");
                    DrawProgressBar(i, 100);
                    Thread.Sleep(downloadTimeMs / 10);
                }
                Console.WriteLine();

                // Cria os argumentos do evento
                var downloadTime = TimeSpan.FromMilliseconds(downloadTimeMs);
                var eventArgs = new DownloadCompletedEventArgs(fileName, fileSize, downloadTime);

                // Dispara o evento de download concluído
                OnDownloadCompleted(eventArgs);
            }

            // Método para disparar o evento de download concluído
            protected virtual void OnDownloadCompleted(DownloadCompletedEventArgs e)
            {
                // Invoca o evento de forma thread-safe
                DownloadCompleted?.Invoke(this, e);
            }

            // Método auxiliar para formatar o tamanho do arquivo
            private string FormatFileSize(long bytes)
            {
                string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
                int counter = 0;
                decimal number = bytes;

                while (Math.Round(number / 1024) >= 1)
                {
                    number = number / 1024;
                    counter++;
                }

                return $"{number:n1} {suffixes[counter]}";
            }

            // Método auxiliar para desenhar uma barra de progresso
            private void DrawProgressBar(int complete, int total, int barSize = 20)
            {
                int filledPart = (int)Math.Round(((double)complete / total) * barSize);

                Console.Write("[");
                for (int i = 0; i < barSize; i++)
                {
                    if (i < filledPart)
                        Console.Write("=");
                    else
                        Console.Write(" ");
                }
                Console.Write("]");
            }
        }

        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("NOTIFICAÇÃO DE CONCLUSÃO DE DOWNLOAD");

            // Cria instância do gerenciador de downloads
            var downloadManager = new DownloadManager();

            // Registra o manipulador do evento de download concluído
            downloadManager.DownloadCompleted += DownloadCompletedHandler;

            // Menu para simular downloads
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nSelecione uma opção de download:");
                Console.WriteLine("1 - Documento pequeno (1 MB)");
                Console.WriteLine("2 - Imagem média (15 MB)");
                Console.WriteLine("3 - Vídeo grande (100 MB)");
                Console.WriteLine("0 - Voltar ao menu principal");

                Console.Write("\nOpção: ");
                string? option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        downloadManager.DownloadFile("documento.pdf", 1 * 1024 * 1024);
                        break;
                    case "2":
                        downloadManager.DownloadFile("imagem.png", 15 * 1024 * 1024);
                        break;
                    case "3":
                        downloadManager.DownloadFile("video.mp4", 100 * 1024 * 1024);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        // Manipulador do evento de download concluído
        static void DownloadCompletedHandler(object? sender, DownloadCompletedEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✓ DOWNLOAD CONCLUÍDO COM SUCESSO!");
            Console.ResetColor();

            Console.WriteLine($"Arquivo: {e.FileName}");
            Console.WriteLine($"Tamanho: {FormatFileSize(e.FileSize)}");
            Console.WriteLine($"Tempo de download: {e.DownloadTime.TotalSeconds:F1} segundos");

            // Calcula e exibe a velocidade média de download
            double speedMBps = (e.FileSize / 1024.0 / 1024.0) / e.DownloadTime.TotalSeconds;
            Console.WriteLine($"Velocidade média: {speedMBps:F2} MB/s");
        }

        // Método auxiliar para formatar o tamanho do arquivo
        private static string FormatFileSize(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
            int counter = 0;
            decimal number = bytes;

            while (Math.Round(number / 1024) >= 1)
            {
                number = number / 1024;
                counter++;
            }

            return $"{number:n1} {suffixes[counter]}";
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("");
            Console.WriteLine($"  EXERCÍCIO 5: {titulo.PadRight(36)} ");
            Console.WriteLine("\n");
        }
    }
}