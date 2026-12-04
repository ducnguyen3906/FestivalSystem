using System;
using System.Windows.Forms;
using FestivalSystem.Data.Repositories;
using FestivalSystem.BusinessLogic.Services;

namespace FestivalSystem.WindowsForm
{
    /// <summary>
    /// Entry point of the Windows Forms application.
    /// It uses the SAME Models / Services / Repository as the Console app.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        // The program starts running here.
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Create a new object and keep it in a variable.
            PersonRepository repository = new PersonRepository();
            PersonService service = new PersonService(repository);

            // Start the window and keep the program running until it is closed.
            Application.Run(new MainForm(service));
        }
    }
}
