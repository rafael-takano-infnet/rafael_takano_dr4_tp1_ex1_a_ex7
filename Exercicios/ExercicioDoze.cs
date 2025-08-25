using System;
using System.Text;

namespace TP1Delegates
{
    public class ExercicioDoze
    {
        public static void Executar()
        {
            Console.Clear();
            ExibirCabecalho("INTEGRAÇÃO DE DELEGATES E EVENTOS EM APLICAÇÃO WEB");

            Console.WriteLine("Este exercício demonstra como integrar delegates e eventos em uma aplicação web ASP.NET Core.");
            Console.WriteLine("Vamos criar uma entidade Event com propriedades e uma página para cadastrar eventos.");
            Console.WriteLine("Quando um novo evento for criado, um delegate será disparado para registrar a criação.\n");

            Console.WriteLine("Pressione qualquer tecla para ver a implementação da entidade Event...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("INTEGRAÇÃO DE DELEGATES E EVENTOS EM APLICAÇÃO WEB");

            // Demonstração do código da entidade Event
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("// Arquivo: Models/Event.cs");
            sb.AppendLine("using System;");
            sb.AppendLine("using System.ComponentModel.DataAnnotations;");
            sb.AppendLine("");
            sb.AppendLine("namespace ProductCatalog.Models");
            sb.AppendLine("{");
            sb.AppendLine("    public class Event");
            sb.AppendLine("    {");
            sb.AppendLine("        public int Id { get; set; }");
            sb.AppendLine("");
            sb.AppendLine("        [Required(ErrorMessage = \"O título do evento é obrigatório\")]");
            sb.AppendLine("        [StringLength(100, ErrorMessage = \"O título deve ter no máximo {1} caracteres\")]");
            sb.AppendLine("        public string Title { get; set; }");
            sb.AppendLine("");
            sb.AppendLine("        [Required(ErrorMessage = \"A data do evento é obrigatória\")]");
            sb.AppendLine("        [DataType(DataType.Date)]");
            sb.AppendLine("        [Display(Name = \"Data do Evento\")]");
            sb.AppendLine("        public DateTime Date { get; set; }");
            sb.AppendLine("");
            sb.AppendLine("        [Required(ErrorMessage = \"O local do evento é obrigatório\")]");
            sb.AppendLine("        [StringLength(200, ErrorMessage = \"O local deve ter no máximo {1} caracteres\")]");
            sb.AppendLine("        public string Location { get; set; }");
            sb.AppendLine("");
            sb.AppendLine("        // Data de criação do registro");
            sb.AppendLine("        public DateTime CreatedAt { get; set; } = DateTime.Now;");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nPressione qualquer tecla para ver a implementação do delegate e evento...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("INTEGRAÇÃO DE DELEGATES E EVENTOS EM APLICAÇÃO WEB");

            // Demonstração do código do gerenciador de eventos
            sb.Clear();
            sb.AppendLine("// Arquivo: Services/EventLogger.cs");
            sb.AppendLine("using System;");
            sb.AppendLine("using ProductCatalog.Models;");
            sb.AppendLine("using Microsoft.Extensions.Logging;");
            sb.AppendLine("");
            sb.AppendLine("namespace ProductCatalog.Services");
            sb.AppendLine("{");
            sb.AppendLine("    public class EventLogger");
            sb.AppendLine("    {");
            sb.AppendLine("        private readonly ILogger<EventLogger> _logger;");
            sb.AppendLine("        ");
            sb.AppendLine("        // Delegate estático para registrar a criação de eventos");
            sb.AppendLine("        // Qualquer código pode se inscrever neste evento para receber notificações");
            sb.AppendLine("        public static Action<Event>? EventCreated;");
            sb.AppendLine("");
            sb.AppendLine("        public EventLogger(ILogger<EventLogger> logger)");
            sb.AppendLine("        {");
            sb.AppendLine("            _logger = logger;");
            sb.AppendLine("            ");
            sb.AppendLine("            // Registra o método de log quando um evento é criado");
            sb.AppendLine("            EventCreated += LogEventCreation;");
            sb.AppendLine("        }");
            sb.AppendLine("");
            sb.AppendLine("        private void LogEventCreation(Event eventItem)");
            sb.AppendLine("        {");
            sb.AppendLine("            // Log no console");
            sb.AppendLine("            Console.ForegroundColor = ConsoleColor.Green;");
            sb.AppendLine("            Console.WriteLine(\"==================================================\");");
            sb.AppendLine("            Console.WriteLine($\"Novo evento criado: {eventItem.Title}\");");
            sb.AppendLine("            Console.WriteLine($\"Data: {eventItem.Date:dd/MM/yyyy}\");");
            sb.AppendLine("            Console.WriteLine($\"Local: {eventItem.Location}\");");
            sb.AppendLine("            Console.WriteLine($\"Horário do registro: {DateTime.Now:HH:mm:ss}\");");
            sb.AppendLine("            Console.WriteLine(\"==================================================\");");
            sb.AppendLine("            Console.ResetColor();");
            sb.AppendLine("            ");
            sb.AppendLine("            // Log via ILogger (vai para o sistema de logging configurado)");
            sb.AppendLine("            _logger.LogInformation(");
            sb.AppendLine("                \"Evento criado: {Title} - Data: {Date} - Local: {Location}\", ");
            sb.AppendLine("                eventItem.Title, ");
            sb.AppendLine("                eventItem.Date.ToString(\"dd/MM/yyyy\"), ");
            sb.AppendLine("                eventItem.Location);");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nPressione qualquer tecla para ver a página de criação de eventos...");
            Console.ReadKey();
            Console.Clear();

            ExibirCabecalho("INTEGRAÇÃO DE DELEGATES E EVENTOS EM APLICAÇÃO WEB");

            // Demonstração do code-behind da página de criação de eventos
            sb.Clear();
            sb.AppendLine("// Arquivo: Pages/CreateEvent.cshtml.cs");
            sb.AppendLine("using Microsoft.AspNetCore.Mvc;");
            sb.AppendLine("using Microsoft.AspNetCore.Mvc.RazorPages;");
            sb.AppendLine("using ProductCatalog.Models;");
            sb.AppendLine("using ProductCatalog.Services;");
            sb.AppendLine("");
            sb.AppendLine("namespace ProductCatalog.Pages");
            sb.AppendLine("{");
            sb.AppendLine("    public class CreateEventModel : PageModel");
            sb.AppendLine("    {");
            sb.AppendLine("        private readonly EventLogger _eventLogger;");
            sb.AppendLine("");
            sb.AppendLine("        [BindProperty]");
            sb.AppendLine("        public Event Event { get; set; }");
            sb.AppendLine("        ");
            sb.AppendLine("        public bool EventCreated { get; private set; }");
            sb.AppendLine("");
            sb.AppendLine("        public CreateEventModel(EventLogger eventLogger)");
            sb.AppendLine("        {");
            sb.AppendLine("            _eventLogger = eventLogger;");
            sb.AppendLine("            Event = new Event();");
            sb.AppendLine("        }");
            sb.AppendLine("");
            sb.AppendLine("        public void OnGet()");
            sb.AppendLine("        {");
            sb.AppendLine("            EventCreated = false;");
            sb.AppendLine("        }");
            sb.AppendLine("");
            sb.AppendLine("        public IActionResult OnPost()");
            sb.AppendLine("        {");
            sb.AppendLine("            if (!ModelState.IsValid)");
            sb.AppendLine("            {");
            sb.AppendLine("                return Page();");
            sb.AppendLine("            }");
            sb.AppendLine("");
            sb.AppendLine("            // Em uma aplicação real, seria salvo no banco de dados");
            sb.AppendLine("            // _eventRepository.AddEvent(Event);");
            sb.AppendLine("            ");
            sb.AppendLine("            // Dispara o delegate Action<Event> para notificar");
            sb.AppendLine("            // qualquer código que esteja escutando este evento");
            sb.AppendLine("            EventLogger.EventCreated?.Invoke(Event);");
            sb.AppendLine("            ");
            sb.AppendLine("            EventCreated = true;");
            sb.AppendLine("            return Page();");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
            sb.AppendLine("}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(sb.ToString());
            Console.ResetColor();

            Console.WriteLine("\nExplicação da Integração de Delegates e Eventos em Web:");
            Console.WriteLine("1. Criamos uma entidade Event com as propriedades solicitadas (Título, Data, Local)");
            Console.WriteLine("2. Definimos um delegate estático Action<Event> que pode ser acessado globalmente");
            Console.WriteLine("3. Quando um evento é criado via formulário, o método OnPost() é chamado");
            Console.WriteLine("4. No OnPost(), invocamos o delegate para notificar todos os assinantes");
            Console.WriteLine("5. O EventLogger assina este delegate e executa a lógica de registro");
            Console.WriteLine("6. Esta abordagem permite separar completamente a lógica de criação da lógica de log");
            Console.WriteLine("7. Novos assinantes podem ser adicionados sem modificar o código de criação de eventos");
        }

        private static void ExibirCabecalho(string titulo)
        {
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║  EXERCÍCIO 12: {titulo.PadRight(35)} ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝\n");
        }
    }
}