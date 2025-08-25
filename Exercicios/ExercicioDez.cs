using System;
using System.Text;

namespace TP1Delegates
{
    public class ExercicioDez
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("IMPLEMENTAÇÃO DE FORMULÁRIO EM RAZOR PAGES");

            Console.WriteLine("Este exercício demonstra a implementação de um formulário em uma aplicação Razor Pages.");
            Console.WriteLine("Vamos criar uma página AddProduct.cshtml no projeto ProductCatalog criado no Exercício 8.\n");

            Console.WriteLine("Pressione qualquer tecla para ver a implementação...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("IMPLEMENTAÇÃO DE FORMULÁRIO EM RAZOR PAGES");

            // Demonstração do código da página Razor para um formulário
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("// Arquivo: AddProduct.cshtml");
            sb.AppendLine("@page");
            sb.AppendLine("@model ProductCatalog.Pages.AddProductModel");
            sb.AppendLine("@{");
            sb.AppendLine("    ViewData[\"Title\"] = \"Adicionar Produto\";");
            sb.AppendLine("}");
            sb.AppendLine("");
            sb.AppendLine("<h2>Adicionar Novo Produto</h2>");
            sb.AppendLine("");
            sb.AppendLine("<div class=\"row\">");
            sb.AppendLine("    <div class=\"col-md-6\">");
            sb.AppendLine("        <form method=\"post\">");
            sb.AppendLine("            <div class=\"form-group mb-3\">");
            sb.AppendLine("                <label asp-for=\"Product.Name\" class=\"control-label\">Nome do Produto:</label>");
            sb.AppendLine("                <input asp-for=\"Product.Name\" class=\"form-control\" />");
            sb.AppendLine("                <span asp-validation-for=\"Product.Name\" class=\"text-danger\"></span>");
            sb.AppendLine("            </div>");
            sb.AppendLine("            ");
            sb.AppendLine("            <div class=\"form-group mb-3\">");
            sb.AppendLine("                <label asp-for=\"Product.Price\" class=\"control-label\">Preço (R$):</label>");
            sb.AppendLine("                <input asp-for=\"Product.Price\" class=\"form-control\" type=\"number\" step=\"0.01\" />");
            sb.AppendLine("                <span asp-validation-for=\"Product.Price\" class=\"text-danger\"></span>");
            sb.AppendLine("            </div>");
            sb.AppendLine("            ");
            sb.AppendLine("            <div class=\"form-group\">");
            sb.AppendLine("                <button type=\"submit\" class=\"btn btn-primary\">Adicionar</button>");
            sb.AppendLine("                <a asp-page=\"Index\" class=\"btn btn-secondary\">Cancelar</a>");
            sb.AppendLine("            </div>");
            sb.AppendLine("        </form>");
            sb.AppendLine("    </div>");
            sb.AppendLine("</div>");
            sb.AppendLine("");
            sb.AppendLine("@if (Model.FormSubmitted)");
            sb.AppendLine("{");
            sb.AppendLine("    <div class=\"mt-4 p-3 bg-light\">");
            sb.AppendLine("        <h3>Dados do Produto Adicionado:</h3>");
            sb.AppendLine("        <dl class=\"row\">");
            sb.AppendLine("            <dt class=\"col-sm-3\">Nome:</dt>");
            sb.AppendLine("            <dd class=\"col-sm-9\">@Model.Product.Name</dd>");
            sb.AppendLine("            ");
            sb.AppendLine("            <dt class=\"col-sm-3\">Preço:</dt>");
            sb.AppendLine("            <dd class=\"col-sm-9\">R$ @Model.Product.Price.ToString(\"F2\")</dd>");
            sb.AppendLine("        </dl>");
            sb.AppendLine("    </div>");
            sb.AppendLine("}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nPressione qualquer tecla para ver o code-behind da página...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("IMPLEMENTAÇÃO DE FORMULÁRIO EM RAZOR PAGES");

            // Demonstração do código code-behind
            sb.Clear();
            sb.AppendLine("// Arquivo: AddProduct.cshtml.cs");
            sb.AppendLine("using Microsoft.AspNetCore.Mvc;");
            sb.AppendLine("using Microsoft.AspNetCore.Mvc.RazorPages;");
            sb.AppendLine("using System.ComponentModel.DataAnnotations;");
            sb.AppendLine("");
            sb.AppendLine("namespace ProductCatalog.Pages");
            sb.AppendLine("{");
            sb.AppendLine("    public class AddProductModel : PageModel");
            sb.AppendLine("    {");
            sb.AppendLine("        [BindProperty]");
            sb.AppendLine("        public ProductInputModel Product { get; set; }");
            sb.AppendLine("        ");
            sb.AppendLine("        public bool FormSubmitted { get; private set; }");
            sb.AppendLine("");
            sb.AppendLine("        public AddProductModel()");
            sb.AppendLine("        {");
            sb.AppendLine("            Product = new ProductInputModel();");
            sb.AppendLine("        }");
            sb.AppendLine("");
            sb.AppendLine("        public void OnGet()");
            sb.AppendLine("        {");
            sb.AppendLine("            // Inicialização quando a página é carregada pela primeira vez");
            sb.AppendLine("            FormSubmitted = false;");
            sb.AppendLine("        }");
            sb.AppendLine("");
            sb.AppendLine("        public IActionResult OnPost()");
            sb.AppendLine("        {");
            sb.AppendLine("            if (!ModelState.IsValid)");
            sb.AppendLine("            {");
            sb.AppendLine("                return Page();");
            sb.AppendLine("            }");
            sb.AppendLine("");
            sb.AppendLine("            // Em uma aplicação real, aqui seria feita a persistência no banco de dados");
            sb.AppendLine("            // Por exemplo: _productService.AddProduct(Product);");
            sb.AppendLine("            ");
            sb.AppendLine("            // Marca que o formulário foi submetido para exibir os dados na página");
            sb.AppendLine("            FormSubmitted = true;");
            sb.AppendLine("            ");
            sb.AppendLine("            // Retorna para a mesma página, exibindo os dados enviados");
            sb.AppendLine("            return Page();");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
            sb.AppendLine("");
            sb.AppendLine("    public class ProductInputModel");
            sb.AppendLine("    {");
            sb.AppendLine("        [Required(ErrorMessage = \"O nome do produto é obrigatório\")]");
            sb.AppendLine("        [StringLength(100, ErrorMessage = \"O nome deve ter no máximo {1} caracteres\")]");
            sb.AppendLine("        public string Name { get; set; }");
            sb.AppendLine("");
            sb.AppendLine("        [Required(ErrorMessage = \"O preço do produto é obrigatório\")]");
            sb.AppendLine("        [Range(0.01, 99999.99, ErrorMessage = \"O preço deve estar entre {1} e {2}\")]");
            sb.AppendLine("        [DataType(DataType.Currency)]");
            sb.AppendLine("        public decimal Price { get; set; }");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nExplicação do Formulário em Razor Pages:");
            Console.WriteLine("1. Criamos uma página AddProduct.cshtml com um formulário HTML para entrada de dados");
            Console.WriteLine("2. O formulário usa tag helpers do ASP.NET Core (asp-for, asp-validation-for) para vinculação");
            Console.WriteLine("3. Na classe modelo (AddProductModel), usamos [BindProperty] para vincular os campos do formulário");
            Console.WriteLine("4. O método OnPost() é chamado quando o formulário é enviado");
            Console.WriteLine("5. Após o envio bem-sucedido, os dados são exibidos novamente na página");
            Console.WriteLine("6. As anotações de validação garantem que os dados do formulário sejam válidos");
        }

        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║  EXERCÍCIO 10: {titulo.PadRight(35)} ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");
        }
    }
}