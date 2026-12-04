using System;
using System.Collections.Generic;
using FestivalSystem.Data.Entities;

namespace FestivalSystem.Presentation.Views
{
    /// <summary>
    /// VIEW: only prints text and reads what the user types.
    /// There is NO SQL and no business rule in this class.
    /// </summary>
    public class ConsoleView
    {
        // Prints the main menu.
        public void ShowMainMenu()
        {
            Console.Clear();
            // Print text on the console screen.
            Console.WriteLine("=========================================");
            Console.WriteLine("   MUSIC FESTIVAL OPERATIONS SYSTEM");
            Console.WriteLine("=========================================");
            Console.WriteLine(" 1. Add a new record");
            Console.WriteLine(" 2. View all records");
            Console.WriteLine(" 3. View records by role");
            Console.WriteLine(" 4. Edit a record (by PersonID)");
            Console.WriteLine(" 5. Delete a record (by PersonID)");
            Console.WriteLine(" 6. Search by name or email");
            Console.WriteLine(" 7. Export records to CSV");
            Console.WriteLine(" 0. Exit");
            Console.WriteLine("-----------------------------------------");
        }

        // Prints the role menu (Performer / Crew / Vendor).
        public void ShowRoleMenu()
        {
            // Print text on the console screen.
            Console.WriteLine();
            Console.WriteLine(" 1. Performer");
            Console.WriteLine(" 2. Crew");
            Console.WriteLine(" 3. Vendor");
            Console.WriteLine(" 0. Cancel");
        }

        // Shows a question and returns the answer (never null)
        public string Ask(string prompt)
        {
            // Print text on the console screen.
            Console.Write(prompt + ": ");
            // Read what the user types until Enter is pressed.
            string input = Console.ReadLine();
            // Check this condition; the block below runs only when it is true.
            if (input == null)
            {
                // Send the result back to the code that called this method.
                return "";
            }
            // Send the result back to the code that called this method.
            return input.Trim();
        }

        // Asks a Yes / No question and keeps asking until the answer is Y or N
        public bool Confirm(string question)
        {
            // Endless loop: it only stops with 'return' when the answer is valid.
            while (true)
            {
                // Declare a variable (and give it a first value).
                string answer = Ask(question + " (Y/N)").ToUpper();
                // Check this condition; the block below runs only when it is true.
                if (answer == "Y" || answer == "YES") return true;
                if (answer == "N" || answer == "NO") return false;
                ShowError("Please type Y or N.");
            }
        }

        // Prints a success message in green.
        public void ShowMessage(string message)
        {
            // Change the text colour of the console.
            Console.ForegroundColor = ConsoleColor.Green;
            // Print text on the console screen.
            Console.WriteLine(message);
            // Change the text colour of the console.
            Console.ResetColor();
        }

        // Prints an error message in red.
        public void ShowError(string message)
        {
            // Change the text colour of the console.
            Console.ForegroundColor = ConsoleColor.Red;
            // Print text on the console screen.
            Console.WriteLine("Error: " + message);
            // Change the text colour of the console.
            Console.ResetColor();
        }

        // Prints a list of people. GetDetails() is POLYMORPHIC:
        // each role prints its own details.
        public void ShowPeople(string title, List<Person> people)
        {
            // Print text on the console screen.
            Console.WriteLine();
            Console.WriteLine("--- " + title + " ---");
            // Check this condition; the block below runs only when it is true.
            if (people.Count == 0)
            {
                // Print text on the console screen.
                Console.WriteLine("No records found.");
                // Leave this method now.
                return;
            }

            // Repeat the block below once for every item in the list.
            foreach (Person person in people)
            {
                // Print text on the console screen.
                Console.WriteLine("[" + person.PersonID + "] " + person.Name + " (" + person.Role + ")");
                Console.WriteLine("      Tel: " + person.Telephone + " | Email: " + person.Email);
                Console.WriteLine("      " + person.GetDetails());
            }
            // Print text on the console screen.
            Console.WriteLine("Total: " + people.Count + " record(s)");
        }

        // Prints one person with their details.
        public void ShowOnePerson(Person person)
        {
            // Print text on the console screen.
            Console.WriteLine();
            Console.WriteLine("[" + person.PersonID + "] " + person.Name + " (" + person.Role + ")");
            Console.WriteLine("      Tel: " + person.Telephone + " | Email: " + person.Email);
            Console.WriteLine("      " + person.GetDetails());
            Console.WriteLine();
        }

        // Waits for Enter so the user can read the screen.
        public void Pause()
        {
            // Print text on the console screen.
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            // Read what the user types until Enter is pressed.
            Console.ReadLine();
        }
    }
}
