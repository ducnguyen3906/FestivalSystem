using System;
using System.Text;
using FestivalSystem.Presentation.Controllers;
using FestivalSystem.Presentation.Views;
using FestivalSystem.Data.Repositories;
using FestivalSystem.BusinessLogic.Services;

namespace FestivalSystem.Presentation
{
    /// <summary>
    /// Entry point of the Console application.
    /// It only creates the objects (Repository -> Service -> View -> Controller) and starts the menu.
    /// </summary>
    internal class Program
    {
        // The program starts running here.
        static void Main(string[] args)
        {
            // Allows Vietnamese / accented letters to display and be typed correctly
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            // Create a new object and keep it in a variable.
            PersonRepository repository = new PersonRepository();   // Data Access layer
            PersonService service = new PersonService(repository);  // Business layer
            ConsoleView view = new ConsoleView();                   // View (screen only)
            MenuController controller = new MenuController(service, view); // Controller

            controller.Run();
        }
    }
}
