using System;
using System.Text;

namespace TP1Delegates
{
    public class ExercicioNove
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("ESTRUTURA DE PROJETO ASP.NET CORE");

            // Este exercício explica os principais componentes da estrutura ASP.NET Core
            Console.WriteLine("Este exercício explora os principais componentes da estrutura de um projeto ASP.NET Core Razor Pages.");
            Console.WriteLine("Vamos responder às quatro perguntas principais sobre a estrutura do projeto:\n");

            Console.WriteLine("Pressione qualquer tecla para ver a primeira pergunta...");
            Console.ReadKey();
            Console.Clear();

            // Pergunta 1
            ExibirCabecalho("ESTRUTURA DE PROJETO ASP.NET CORE");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1. Qual a função da pasta Pages?");
            Console.ResetColor();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("\nA pasta Pages é o diretório principal para armazenar as páginas Razor da aplicação. No modelo Razor Pages,");
            sb.AppendLine("cada página consiste tipicamente em dois arquivos:");
            sb.AppendLine("");
            sb.AppendLine("- Um arquivo .cshtml que contém o HTML e as expressões Razor (marcação)");
            sb.AppendLine("- Um arquivo .cshtml.cs de \"code-behind\" que contém a lógica da página (modelo da página)");
            sb.AppendLine("");
            sb.AppendLine("A pasta Pages é o local padrão a partir do qual o sistema de roteamento do ASP.NET Core procura");
            sb.AppendLine("páginas para responder às requisições HTTP. As páginas seguem uma estrutura hierárquica, onde a URL");
            sb.AppendLine("da aplicação corresponde à estrutura de pastas e nomes de arquivos dentro do diretório Pages.");
            sb.AppendLine("");
            sb.AppendLine("Dentro da pasta Pages, podemos também encontrar:");
            sb.AppendLine("");
            sb.AppendLine("- Pasta Shared: Contém elementos de layout e componentes reutilizáveis em todas as páginas");
            sb.AppendLine("- Arquivos _ViewImports.cshtml e _ViewStart.cshtml: Fornecem configurações e diretivas comuns para todas as páginas");

            Console.WriteLine(sb.ToString());

            Console.WriteLine("\nPressione qualquer tecla para ver a próxima pergunta...");
            Console.ReadKey();
            Console.Clear();

            // Pergunta 2
            ExibirCabecalho("ESTRUTURA DE PROJETO ASP.NET CORE");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("2. O que faz o arquivo Program.cs?");
            Console.ResetColor();

            sb.Clear();
            sb.AppendLine("\nO arquivo Program.cs é o ponto de entrada da aplicação ASP.NET Core. Desde o .NET 6, este arquivo");
            sb.AppendLine("adota uma abordagem minimalista (minimal hosting model) e tem as seguintes responsabilidades:");
            sb.AppendLine("");
            sb.AppendLine("- Iniciar a aplicação web");
            sb.AppendLine("- Configurar o host da aplicação e os serviços necessários");
            sb.AppendLine("- Definir o pipeline de processamento HTTP (middleware)");
            sb.AppendLine("- Iniciar o servidor web");
            sb.AppendLine("");
            sb.AppendLine("As principais operações realizadas no Program.cs incluem:");
            sb.AppendLine("");
            sb.AppendLine("1. Criar o builder da aplicação web");
            sb.AppendLine("2. Registrar serviços no contêiner de injeção de dependência");
            sb.AppendLine("3. Configurar o ambiente (development, staging, production)");
            sb.AppendLine("4. Configurar o pipeline de middleware (roteamento, autenticação, autorização, etc.)");
            sb.AppendLine("5. Configurar endpoints da aplicação");
            sb.AppendLine("6. Iniciar o servidor para escutar requisições HTTP");

            Console.WriteLine(sb.ToString());

            Console.WriteLine("\nPressione qualquer tecla para ver a próxima pergunta...");
            Console.ReadKey();
            Console.Clear();

            // Pergunta 3
            ExibirCabecalho("ESTRUTURA DE PROJETO ASP.NET CORE");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("3. Onde são configurados os serviços da aplicação?");
            Console.ResetColor();

            sb.Clear();
            sb.AppendLine("\nOs serviços da aplicação são configurados no próprio arquivo Program.cs, especificamente na seção");
            sb.AppendLine("que utiliza o objeto 'builder'. Exemplo:");
            sb.AppendLine("");
            Console.ForegroundColor = ConsoleColor.Green;
            sb.AppendLine("var builder = WebApplication.CreateBuilder(args);");
            sb.AppendLine("");
            sb.AppendLine("// Aqui são configurados os serviços da aplicação");
            sb.AppendLine("builder.Services.AddRazorPages();");
            sb.AppendLine("builder.Services.AddDbContext<ApplicationDbContext>();");
            sb.AppendLine("builder.Services.AddScoped<IProductService, ProductService>();");
            sb.AppendLine("// Outros serviços...");
            Console.ResetColor();
            sb.AppendLine("");
            sb.AppendLine("O método 'builder.Services' dá acesso à coleção de serviços do contêiner de injeção de dependência, onde podemos:");
            sb.AppendLine("");
            sb.AppendLine("- Registrar serviços integrados do framework (como AddRazorPages())");
            sb.AppendLine("- Registrar conexões com bancos de dados (AddDbContext)");
            sb.AppendLine("- Registrar nossos próprios serviços (AddTransient, AddScoped, AddSingleton)");
            sb.AppendLine("- Configurar opções para os serviços registrados");
            sb.AppendLine("");
            sb.AppendLine("Esta centralização da configuração de serviços facilita a manutenção e o teste unitário da aplicação,");
            sb.AppendLine("seguindo o princípio de inversão de controle.");

            Console.WriteLine(sb.ToString());

            Console.WriteLine("\nPressione qualquer tecla para ver a última pergunta...");
            Console.ReadKey();
            Console.Clear();

            // Pergunta 4
            ExibirCabecalho("ESTRUTURA DE PROJETO ASP.NET CORE");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("4. Como é feito o roteamento de URLs?");
            Console.ResetColor();

            sb.Clear();
            sb.AppendLine("\nNo ASP.NET Core com Razor Pages, o roteamento de URLs é feito principalmente de forma convencional,");
            sb.AppendLine("onde o caminho da URL corresponde diretamente à estrutura de arquivos na pasta Pages.");
            sb.AppendLine("");
            sb.AppendLine("Roteamento Básico:");
            sb.AppendLine("");
            sb.AppendLine("- A URL '/' corresponde ao arquivo 'Pages/Index.cshtml'");
            sb.AppendLine("- A URL '/Contact' corresponde ao arquivo 'Pages/Contact.cshtml'");
            sb.AppendLine("- A URL '/Products/Details' corresponde ao arquivo 'Pages/Products/Details.cshtml'");
            sb.AppendLine("");
            sb.AppendLine("Configuração de Roteamento:");
            sb.AppendLine("");
            sb.AppendLine("O roteamento é configurado no arquivo Program.cs com a chamada ao método 'app.MapRazorPages()',");
            sb.AppendLine("que adiciona o middleware de roteamento específico para Razor Pages ao pipeline de processamento HTTP.");
            sb.AppendLine("");
            Console.ForegroundColor = ConsoleColor.Green;
            sb.AppendLine("app.UseRouting();   // Habilita o middleware de roteamento");
            sb.AppendLine("app.MapRazorPages(); // Adiciona o endpoint para Razor Pages");
            Console.ResetColor();
            sb.AppendLine("");
            sb.AppendLine("Personalização do Roteamento:");
            sb.AppendLine("");
            sb.AppendLine("As Razor Pages também permitem personalizar o roteamento através da diretiva @page no início de cada arquivo .cshtml:");
            sb.AppendLine("");
            Console.ForegroundColor = ConsoleColor.Green;
            sb.AppendLine("@page \"rota-personalizada\"  // Altera a rota para esta página");
            sb.AppendLine("@page \"{id:int}\"           // Adiciona um parâmetro de rota obrigatório");
            sb.AppendLine("@page \"{id:int?}\"          // Adiciona um parâmetro de rota opcional");
            Console.ResetColor();
            sb.AppendLine("");
            sb.AppendLine("Além disso, é possível definir rotas mais complexas programaticamente usando:");
            sb.AppendLine("- O método 'OnGet', 'OnPost', etc. no arquivo de code-behind");
            sb.AppendLine("- Atributos de roteamento como '[Route]'");
            sb.AppendLine("- Configurações adicionais no middleware de roteamento");
            sb.AppendLine("");
            sb.AppendLine("Este sistema de roteamento flexível é uma das principais vantagens do modelo Razor Pages,");
            sb.AppendLine("pois simplifica o desenvolvimento de aplicações web mantendo uma estrutura clara e organizada.");

            Console.WriteLine(sb.ToString());

            Console.WriteLine("\nEstas são as respostas às principais perguntas sobre a estrutura de um projeto ASP.NET Core.");
            Console.WriteLine("Essas informações ajudarão você a compreender melhor como o framework funciona e como");
            Console.WriteLine("organizar seu código de forma eficiente.");
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║  EXERCÍCIO 9: {titulo.PadRight(36)} ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");
        }
    }
}