using System;
using System.Text;
using System.Threading;

namespace TP1Delegates
{
    public class ExercicioOito
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("APLICAÇÃO WEB COM RAZOR PAGES");

            // Este exercício mostra a estrutura de uma aplicação Razor Pages
            Console.WriteLine("Este exercício mostra como construir uma aplicação web ASP.NET Core com Razor Pages.");
            Console.WriteLine("Como não podemos executar diretamente uma aplicação web neste ambiente de console,");
            Console.WriteLine("mostrarei a estrutura de projeto e o código necessário para criar essa aplicação.\n");

            Console.WriteLine("Pressione qualquer tecla para ver a estrutura do projeto...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("ESTRUTURA DE PROJETO RAZOR PAGES");

            // Mostra a estrutura de diretórios de um projeto ASP.NET Core Razor Pages
            Console.WriteLine("ProductCatalog/");
            Console.WriteLine("  ├── Properties/");
            Console.WriteLine("  │   └── launchSettings.json");
            Console.WriteLine("  ├── Pages/");
            Console.WriteLine("  │   ├── _ViewImports.cshtml      // Importações comuns para todas as páginas");
            Console.WriteLine("  │   ├── _ViewStart.cshtml        // Configurações iniciais para todas as páginas");
            Console.WriteLine("  │   ├── Shared/                  // Layout compartilhado");
            Console.WriteLine("  │   │   ├── _Layout.cshtml       // Template principal da aplicação");
            Console.WriteLine("  │   │   └── _ValidationScriptsPartial.cshtml");
            Console.WriteLine("  │   ├── Error.cshtml             // Página de erro");
            Console.WriteLine("  │   ├── Error.cshtml.cs          // Code-behind da página de erro");
            Console.WriteLine("  │   ├── Index.cshtml             // Página inicial (listagem de produtos)");
            Console.WriteLine("  │   ├── Index.cshtml.cs          // Code-behind da página inicial");
            Console.WriteLine("  │   ├── Privacy.cshtml           // Página de privacidade");
            Console.WriteLine("  │   └── Privacy.cshtml.cs        // Code-behind da página de privacidade");
            Console.WriteLine("  ├── wwwroot/                     // Arquivos estáticos");
            Console.WriteLine("  │   ├── css/");
            Console.WriteLine("  │   │   └── site.css");
            Console.WriteLine("  │   ├── js/");
            Console.WriteLine("  │   │   └── site.js");
            Console.WriteLine("  │   └── lib/                     // Bibliotecas de cliente");
            Console.WriteLine("  ├── appsettings.json             // Configurações da aplicação");
            Console.WriteLine("  ├── appsettings.Development.json // Configurações específicas para desenvolvimento");
            Console.WriteLine("  ├── Program.cs                   // Ponto de entrada da aplicação");
            Console.WriteLine("  └── ProductCatalog.csproj        // Arquivo de projeto");

            Console.WriteLine("\nPressione qualquer tecla para ver o código do Program.cs...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("CÓDIGO DO PROGRAM.CS");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("using Microsoft.AspNetCore.Builder;");
            sb.AppendLine("using Microsoft.Extensions.DependencyInjection;");
            sb.AppendLine("using Microsoft.Extensions.Hosting;");
            sb.AppendLine();
            sb.AppendLine("var builder = WebApplication.CreateBuilder(args);");
            sb.AppendLine();
            sb.AppendLine("// Adiciona serviços ao contêiner.");
            sb.AppendLine("builder.Services.AddRazorPages();");
            sb.AppendLine();
            sb.AppendLine("var app = builder.Build();");
            sb.AppendLine();
            sb.AppendLine("// Configura o pipeline de requisição HTTP.");
            sb.AppendLine("if (app.Environment.IsDevelopment())");
            sb.AppendLine("{");
            sb.AppendLine("    app.UseDeveloperExceptionPage();");
            sb.AppendLine("}");
            sb.AppendLine("else");
            sb.AppendLine("{");
            sb.AppendLine("    app.UseExceptionHandler(\"/Error\");");
            sb.AppendLine("    app.UseHsts();");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine("app.UseHttpsRedirection();");
            sb.AppendLine("app.UseStaticFiles();");
            sb.AppendLine();
            sb.AppendLine("app.UseRouting();");
            sb.AppendLine();
            sb.AppendLine("app.UseAuthorization();");
            sb.AppendLine();
            sb.AppendLine("app.MapRazorPages();");
            sb.AppendLine();
            sb.AppendLine("app.Run();");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nPressione qualquer tecla para ver o código da página Index.cshtml...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("CÓDIGO DA PÁGINA INDEX.CSHTML");

            sb.Clear();
            sb.AppendLine("@page");
            sb.AppendLine("@model IndexModel");
            sb.AppendLine("@{");
            sb.AppendLine("    ViewData[\"Title\"] = \"Catálogo de Produtos\";");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine("<div class=\"text-center\">");
            sb.AppendLine("    <h1 class=\"display-4\">Bem-vindo ao Catálogo de Produtos</h1>");
            sb.AppendLine("    <p>Confira nossa seleção de produtos disponíveis:</p>");
            sb.AppendLine("</div>");
            sb.AppendLine();
            sb.AppendLine("<div class=\"container mt-4\">");
            sb.AppendLine("    <div class=\"row\">");
            sb.AppendLine("        <div class=\"col-md-12\">");
            sb.AppendLine("            <h2>Nossos Produtos</h2>");
            sb.AppendLine("            <table class=\"table table-striped\">");
            sb.AppendLine("                <thead>");
            sb.AppendLine("                    <tr>");
            sb.AppendLine("                        <th>ID</th>");
            sb.AppendLine("                        <th>Nome</th>");
            sb.AppendLine("                        <th>Preço</th>");
            sb.AppendLine("                    </tr>");
            sb.AppendLine("                </thead>");
            sb.AppendLine("                <tbody>");
            sb.AppendLine("                    @foreach (var product in Model.Products)");
            sb.AppendLine("                    {");
            sb.AppendLine("                        <tr>");
            sb.AppendLine("                            <td>@product.Id</td>");
            sb.AppendLine("                            <td>@product.Name</td>");
            sb.AppendLine("                            <td>R$ @product.Price.ToString(\"F2\")</td>");
            sb.AppendLine("                        </tr>");
            sb.AppendLine("                    }");
            sb.AppendLine("                </tbody>");
            sb.AppendLine("            </table>");
            sb.AppendLine("        </div>");
            sb.AppendLine("    </div>");
            sb.AppendLine("</div>");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nPressione qualquer tecla para ver o código do code-behind Index.cshtml.cs...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("CÓDIGO DO INDEX.CSHTML.CS");

            sb.Clear();
            sb.AppendLine("using Microsoft.AspNetCore.Mvc.RazorPages;");
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine();
            sb.AppendLine("public class ProductModel");
            sb.AppendLine("{");
            sb.AppendLine("    public int Id { get; set; }");
            sb.AppendLine("    public string Name { get; set; }");
            sb.AppendLine("    public decimal Price { get; set; }");
            sb.AppendLine("}");
            sb.AppendLine();
            sb.AppendLine("public class IndexModel : PageModel");
            sb.AppendLine("{");
            sb.AppendLine("    public List<ProductModel> Products { get; set; }");
            sb.AppendLine();
            sb.AppendLine("    public void OnGet()");
            sb.AppendLine("    {");
            sb.AppendLine("        // Em um cenário real, estes dados viriam de um banco de dados");
            sb.AppendLine("        Products = new List<ProductModel>");
            sb.AppendLine("        {");
            sb.AppendLine("            new ProductModel { Id = 1, Name = \"Laptop Dell XPS 13\", Price = 5999.99m },");
            sb.AppendLine("            new ProductModel { Id = 2, Name = \"Monitor Ultrawide LG\", Price = 1899.90m },");
            sb.AppendLine("            new ProductModel { Id = 3, Name = \"Teclado Mecânico Logitech\", Price = 459.99m }");
            sb.AppendLine("        };");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nPara executar este projeto no Visual Studio:");
            Console.WriteLine("1. Crie um novo projeto ASP.NET Core Web App");
            Console.WriteLine("2. Selecione o modelo \"Web Application\" (não MVC)");
            Console.WriteLine("3. Escolha \"Razor Pages\" como tipo de projeto");
            Console.WriteLine("4. Implemente as páginas conforme mostrado acima");
        }

        // Método para exibir cabeçalho padronizado
        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║  EXERCÍCIO 8: {titulo.PadRight(36)} ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");
        }
    }
}
