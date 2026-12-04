using System.Text;
using FestivalSystem.ConsoleApp.Controllers;

// Enable UTF-8 encoding for accented character input/output
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// Application entry point: initialize and run the main menu controller
MenuController menu = new MenuController();
menu.Run();