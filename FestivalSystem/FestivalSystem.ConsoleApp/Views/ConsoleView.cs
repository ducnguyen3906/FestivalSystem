using FestivalSystem.DataAccess.Models;

namespace FestivalSystem.ConsoleApp.Views
{
    // Presentation layer handling console input and formatted output
    public class ConsoleView
    {
        // Displays the main operations menu
        public void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("   MUSIC FESTIVAL OPERATIONS SYSTEM");
            Console.WriteLine(" 1. Add a new record");
            Console.WriteLine(" 2. View all records");
            Console.WriteLine(" 3. View records by role");
            Console.WriteLine(" 4. Edit a record (by ID)");
            Console.WriteLine(" 5. Delete a record (by ID)");
            Console.WriteLine(" 6. Search by name or email");
            Console.WriteLine(" 0. Exit");
            Console.WriteLine("-----------------------------------------");
        }

        // Displays the role selection submenu
        public void ShowRoleMenu()
        {
            Console.WriteLine();
            Console.WriteLine(" 1. Performer");
            Console.WriteLine(" 2. Crew");
            Console.WriteLine(" 3. Vendor");
            Console.WriteLine(" 0. Cancel");
        }

        // Prompts the user and returns trimmed input
        public string Ask(string question)
        {
            Console.Write(question + ": ");
            string input = Console.ReadLine();
            if (input == null)
            {
                return "";
            }
            return input.Trim();
        }

        // Prompts for a Y/N confirmation until valid input is received
        public bool Confirm(string question)
        {
            while (true)
            {
                string answer = Ask(question + " (Y/N)").ToUpper();
                if (answer == "Y" || answer == "YES") return true;
                if (answer == "N" || answer == "NO") return false;
                ShowError("Please type Y or N.");
            }
        }

        // Prints a success message in green
        public void ShowMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        // Prints an error message in red
        public void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Error: " + message);
            Console.ResetColor();
        }

        // Displays a list of participants using polymorphic details
        public void ShowParticipants(string title, List<Participant> participants)
        {
            Console.WriteLine();
            Console.WriteLine("--- " + title + " ---");
            if (participants.Count == 0)
            {
                Console.WriteLine("No records found.");
                return;
            }

            foreach (Participant participant in participants)
            {
                ShowOne(participant);
            }
            Console.WriteLine("Total: " + participants.Count + " record(s)");
        }

        // Formats and prints a single participant record
        public void ShowOne(Participant participant)
        {
            Console.WriteLine("[" + participant.Id + "] " + participant.FullName + " (" + participant.RoleName + ")");
            Console.WriteLine("      Tel: " + participant.Telephone + " | Email: " + participant.Email);
            Console.WriteLine("      " + participant.GetDetails());
        }

        // Pauses execution until the user presses Enter
        public void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}