using FestivalSystem.Business.Controllers;
using FestivalSystem.ConsoleApp.Views;
using FestivalSystem.DataAccess.Models;
using System.Numerics;

namespace FestivalSystem.ConsoleApp.Controllers;

// Console UI controller routing user menu actions to the business layer
public class MenuController
{
    private ParticipantController controller = new ParticipantController();
    private ConsoleView view = new ConsoleView();

    // Main application loop handling menu selections until exit
    public void Run()
    {
        string choice;
        do
        {
            view.ShowMainMenu();
            choice = view.Ask("Please press a number");

            try
            {
                switch (choice)
                {
                    case "1": AddRecord(); break;
                    case "2": ViewAll(); break;
                    case "3": ViewByRole(); break;
                    case "4": EditRecord(); break;
                    case "5": DeleteRecord(); break;
                    case "6": SearchRecords(); break;
                    case "0": break;
                    default:
                        view.ShowError("Invalid choice. Please type a number from the menu.");
                        break;
                }
            }
            catch (Exception ex)
            {
                view.ShowError("Something went wrong: " + ex.Message);
            }

            if (choice != "0")
            {
                view.Pause();
            }
        }
        while (choice != "0");

        Console.WriteLine("Goodbye!");
    }

    // Collects role-specific inputs and creates a new participant record
    private void AddRecord()
    {
        string role = ChooseRole();
        if (role == null) return;

        string fullName = view.Ask("Name");
        string phone = view.Ask("Telephone");
        string email = view.Ask("Email");

        string message;
        bool ok;

        if (role == "Performer")
        {
            string fee = view.Ask("Fee (example 5000.00)");
            string genres = view.Ask("Genres (exactly " + ParticipantController.RequiredGenreCount + ", separated by commas)");
            ok = controller.CreatePerformer(fullName, phone, email, fee, genres, out message);
        }
        else if (role == "Crew")
        {
            string rate = view.Ask("Hourly rate (example 18.50)");
            string type = view.Ask("Employment type (FullTime or PartTime)");
            string hours = view.Ask("Weekly hours (FullTime 25-40, PartTime 1-24)");
            ok = controller.CreateCrew(fullName, phone, email, rate, type, hours, out message);
        }
        else
        {
            string stall = view.Ask("Stall name");
            string categories = view.Ask("Product categories (exactly " + ParticipantController.RequiredCategoryCount + ", separated by commas)");
            ok = controller.CreateVendor(fullName, phone, email, stall, categories, out message);
        }

        ShowResult(ok, message);
    }

    // Displays all participant records
    private void ViewAll()
    {
        view.ShowParticipants("All records", controller.GetAll());
    }

    // Filters and displays records for a selected role
    private void ViewByRole()
    {
        string role = ChooseRole();
        if (role == null) return;

        view.ShowParticipants(role + " records", controller.GetByRole(role));
    }

    // Updates an existing record while keeping blank inputs unchanged
    private void EditRecord()
    {
        int id;
        if (!int.TryParse(view.Ask("Enter the ID"), out id))
        {
            view.ShowError("The ID must be a whole number.");
            return;
        }

        Participant participant = controller.GetById(id);
        if (participant == null)
        {
            view.ShowError("No record found with ID " + id + ".");
            return;
        }

        Console.WriteLine();
        view.ShowOne(participant);
        Console.WriteLine("Type a new value, or just press Enter to keep the current value. (The role cannot be changed.)");

        string fullName = AskKeep("Name", participant.FullName);
        string phone = AskKeep("Telephone", participant.Telephone);
        string email = AskKeep("Email", participant.Email);

        string message = "";
        bool ok = false;

        if (participant is Performer performer)
        {
            string fee = AskKeep("Fee", performer.Fee.ToString("0.00"));
            string genres = AskKeep("Genres", string.Join(", ", performer.Genres));
            ok = controller.UpdatePerformer(id, fullName, phone, email, fee, genres, out message);
        }
        else if (participant is CrewMember crew)
        {
            string rate = AskKeep("Hourly rate", crew.HourlyRate.ToString("0.00"));
            string type = AskKeep("Employment type", crew.EmploymentType);
            string hours = AskKeep("Weekly hours", crew.WeeklyHours.ToString());
            ok = controller.UpdateCrew(id, fullName, phone, email, rate, type, hours, out message);
        }
        else if (participant is Vendor vendor)
        {
            string stall = AskKeep("Stall name", vendor.StallName);
            string categories = AskKeep("Product categories", string.Join(", ", vendor.Categories));
            ok = controller.UpdateVendor(id, fullName, phone, email, stall, categories, out message);
        }

        ShowResult(ok, message);
    }

    // Deletes a participant record after user confirmation
    private void DeleteRecord()
    {
        int id;
        if (!int.TryParse(view.Ask("Enter the ID"), out id))
        {
            view.ShowError("The ID must be a whole number.");
            return;
        }

        Participant participant = controller.GetById(id);
        if (participant == null)
        {
            view.ShowError("No record found with ID " + id + ".");
            return;
        }

        Console.WriteLine();
        view.ShowOne(participant);
        if (!view.Confirm("Are you sure you want to delete this record?"))
        {
            view.ShowMessage("Delete cancelled.");
            return;
        }

        string message;
        bool ok = controller.Delete(id, out message);
        ShowResult(ok, message);
    }

    // Searches records by partial name or email
    private void SearchRecords()
    {
        string text = view.Ask("Type part of a name or an email");
        view.ShowParticipants("Search results for \"" + text + "\"", controller.Search(text));
    }

    // Prompts user to select a valid role or cancel
    private string ChooseRole()
    {
        while (true)
        {
            view.ShowRoleMenu();
            string answer = view.Ask("Choose a role");
            if (answer == "1") return "Performer";
            if (answer == "2") return "Crew";
            if (answer == "3") return "Vendor";
            if (answer == "0") return null;
            view.ShowError("Invalid choice. Please type 1, 2, 3 or 0.");
        }
    }

    // Prompts for input and retains the existing value if left blank
    private string AskKeep(string label, string currentValue)
    {
        string input = view.Ask(label + " [" + currentValue + "]");
        if (input == "")
        {
            return currentValue;
        }
        return input;
    }

    // Displays success or error feedback
    private void ShowResult(bool ok, string message)
    {
        if (ok)
        {
            view.ShowMessage(message);
        }
        else
        {
            view.ShowError(message);
        }
    }
}