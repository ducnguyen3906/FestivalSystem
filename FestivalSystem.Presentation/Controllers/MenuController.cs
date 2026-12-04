using System;
using System.Collections.Generic;
using System.IO;
using FestivalSystem.Presentation.Views;
using FestivalSystem.Data.Common;
using FestivalSystem.Data.Entities;
using FestivalSystem.BusinessLogic.Services;

namespace FestivalSystem.Presentation.Controllers
{
    /// <summary>
    /// CONTROLLER: reacts to the menu choice, asks the View to show / read things,
    /// and calls the Service (business layer). It contains NO SQL.
    /// </summary>
    public class MenuController
    {
        // Private field: a variable hidden inside the class (encapsulation).
        private readonly PersonService _service;
        private readonly ConsoleView _view;

        // Constructor: receives the service and the view this controller works with.
        public MenuController(PersonService service, ConsoleView view)
        {
            _service = service;
            _view = view;
        }

        // Main loop: show menu -> read choice -> do the action -> repeat
        public void Run()
        {
            // Declare a variable (and give it a first value).
            bool running = true;
            // Keep repeating while the condition is true.
            while (running)
            {
                _view.ShowMainMenu();
                // Declare a variable (and give it a first value).
                string choice = _view.Ask("Choose an option");

                // Try to run this code; if an error happens, jump to the catch block.
                try
                {
                    // Choose which code to run depending on the value.
                    switch (choice)
                    {
                        // Each 'case' is one possible value of the switch.
                        case "1": AddRecord(); break;
                        case "2": ViewAll(); break;
                        case "3": ViewByRole(); break;
                        case "4": EditRecord(); break;
                        case "5": DeleteRecord(); break;
                        case "6": SearchRecords(); break;
                        case "7": ExportRecords(); break;
                        case "0": running = false; break;
                        default:
                            // Tell the view to print a message for the user.
                            _view.ShowError("Invalid choice. Please type a number from the menu.");
                            break;
                    }
                }
                // Handle the error so the program does not crash.
                catch (Exception ex)
                {
                    // Stops the program from crashing (for example when the database is offline)
                    _view.ShowError("Something went wrong: " + ex.Message);
                }

                // Check this condition; the block below runs only when it is true.
                if (running)
                {
                    _view.Pause();
                }
            }
            // Print text on the console screen.
            Console.WriteLine("Goodbye!");
        }

        // ------------------------------------------------------------------
        // Menu actions
        // ------------------------------------------------------------------

        // Menu option 1: asks for the data and adds a new record.
        private void AddRecord()
        {
            // Declare a variable (and give it a first value).
            string role = ChooseRole();
            // Check this condition; the block below runs only when it is true.
            if (role == null) return; // user cancelled

            // Create the right kind of object. Person is the parent type of all three.
            Person person;
            // Check this condition; the block below runs only when it is true.
            if (role == "Performer") person = new Performer();
            // Otherwise, check another condition.
            else if (role == "Crew") person = new Crew();
            // Create a new object and keep it in a variable.
            else person = new Vendor();

            AskCommonFields(person, false);
            AskRoleFields(person, false);

            // Declare a variable (and give it a first value).
            string message;
            // Check this condition; the block below runs only when it is true.
            if (_service.Add(person, out message))
            {
                // Tell the view to print a message for the user.
                _view.ShowMessage(message);
            }
            // Otherwise (all conditions above were false) do this.
            else
            {
                // Tell the view to print a message for the user.
                _view.ShowError(message);
            }
        }

        // Menu option 2: lists all records.
        private void ViewAll()
        {
            // Ask the business layer (service) to do the work.
            List<Person> people = _service.GetAll();
            _view.ShowPeople("All records", people);
        }

        // Menu option 3: lists the records of one role.
        private void ViewByRole()
        {
            // Declare a variable (and give it a first value).
            string role = ChooseRole();
            // Check this condition; the block below runs only when it is true.
            if (role == null) return;

            // Ask the business layer (service) to do the work.
            List<Person> people = _service.GetByRole(role);
            _view.ShowPeople(role + " records", people);
        }

        // Menu option 4: edits an existing record found by PersonID.
        private void EditRecord()
        {
            // Declare a variable (and give it a first value).
            int id;
            // Check this condition; the block below runs only when it is true.
            if (!TryAskId(out id)) return;

            // Ask the business layer (service) to do the work.
            Person person = _service.GetById(id);
            // Check this condition; the block below runs only when it is true.
            if (person == null)
            {
                // Tell the view to print a message for the user.
                _view.ShowError("No record found with ID " + id + ".");
                // Leave this method now.
                return;
            }

            _view.ShowOnePerson(person);
            // Print text on the console screen.
            Console.WriteLine("Type new values, or just press Enter to keep the current value.");
            Console.WriteLine("(The role cannot be changed.)");

            AskCommonFields(person, true);
            AskRoleFields(person, true);

            // Declare a variable (and give it a first value).
            string message;
            // Check this condition; the block below runs only when it is true.
            if (_service.Update(person, out message))
            {
                // Tell the view to print a message for the user.
                _view.ShowMessage(message);
            }
            // Otherwise (all conditions above were false) do this.
            else
            {
                // Tell the view to print a message for the user.
                _view.ShowError(message);
            }
        }

        // Menu option 5: deletes a record after asking for confirmation.
        private void DeleteRecord()
        {
            // Declare a variable (and give it a first value).
            int id;
            // Check this condition; the block below runs only when it is true.
            if (!TryAskId(out id)) return;

            // Ask the business layer (service) to do the work.
            Person person = _service.GetById(id);
            // Check this condition; the block below runs only when it is true.
            if (person == null)
            {
                // Tell the view to print a message for the user.
                _view.ShowError("No record found with ID " + id + ".");
                // Leave this method now.
                return;
            }

            _view.ShowOnePerson(person);
            // Check this condition; the block below runs only when it is true.
            if (!_view.Confirm("Are you sure you want to delete this record?"))
            {
                // Tell the view to print a message for the user.
                _view.ShowMessage("Delete cancelled.");
                // Leave this method now.
                return;
            }

            // Declare a variable (and give it a first value).
            string message;
            // Check this condition; the block below runs only when it is true.
            if (_service.Delete(id, out message))
            {
                // Tell the view to print a message for the user.
                _view.ShowMessage(message);
            }
            // Otherwise (all conditions above were false) do this.
            else
            {
                // Tell the view to print a message for the user.
                _view.ShowError(message);
            }
        }

        // Extension feature 1
        private void SearchRecords()
        {
            // Declare a variable (and give it a first value).
            string text = _view.Ask("Type part of a name or email");
            // Check this condition; the block below runs only when it is true.
            if (text == "")
            {
                // Tell the view to print a message for the user.
                _view.ShowError("Search text cannot be empty.");
                // Leave this method now.
                return;
            }
            // Ask the business layer (service) to do the work.
            List<Person> people = _service.Search(text);
            _view.ShowPeople("Search results for \"" + text + "\"", people);
        }

        // Extension feature 2
        private void ExportRecords()
        {
            // Declare a variable (and give it a first value).
            string fileName = _view.Ask("File name (press Enter for festival_export.csv)");
            // Check this condition; the block below runs only when it is true.
            if (fileName == "")
            {
                fileName = "festival_export.csv";
            }
            // Check this condition; the block below runs only when it is true.
            if (!fileName.ToLower().EndsWith(".csv"))
            {
                fileName = fileName + ".csv";
            }

            // Declare a variable (and give it a first value).
            string fullPath = Path.GetFullPath(fileName);
            string message;
            // Check this condition; the block below runs only when it is true.
            if (_service.ExportToCsv(_service.GetAll(), fullPath, out message))
            {
                // Tell the view to print a message for the user.
                _view.ShowMessage(message);
            }
            // Otherwise (all conditions above were false) do this.
            else
            {
                // Tell the view to print a message for the user.
                _view.ShowError(message);
            }
        }

        // ------------------------------------------------------------------
        // Helpers that ask the user for data
        // ------------------------------------------------------------------

        // Shows the role menu until the user picks a valid role. Returns null if cancelled.
        private string ChooseRole()
        {
            // Endless loop: it only stops with 'return' when the answer is valid.
            while (true)
            {
                _view.ShowRoleMenu();
                // Declare a variable (and give it a first value).
                string choice = _view.Ask("Choose a role");
                // Check this condition; the block below runs only when it is true.
                if (choice == "1") return "Performer";
                if (choice == "2") return "Crew";
                if (choice == "3") return "Vendor";
                if (choice == "0") return null;
                // Tell the view to print a message for the user.
                _view.ShowError("Invalid choice. Please type 1, 2, 3 or 0.");
            }
        }

        // Asks for a PersonID. Returns false if the text is not a whole number.
        private bool TryAskId(out int id)
        {
            // Declare a variable (and give it a first value).
            string text = _view.Ask("Enter PersonID");
            // Check this condition; the block below runs only when it is true.
            if (!int.TryParse(text, out id))
            {
                // Tell the view to print a message for the user.
                _view.ShowError("PersonID must be a whole number.");
                // Send the result back to the code that called this method.
                return false;
            }
            // Send the result back to the code that called this method.
            return true;
        }

        // Asks one question again and again until the answer is accepted.
        // 'apply' is a small piece of code that saves the answer (it throws ArgumentException when invalid).
        // When editing (edit = true), pressing Enter means "keep the current value".
        private void AskField(string label, string currentValue, bool edit, Action<string> apply)
        {
            // Endless loop: it only stops with 'return' when the answer is valid.
            while (true)
            {
                // Declare a variable (and give it a first value).
                string prompt = label;
                // Check this condition; the block below runs only when it is true.
                if (edit)
                {
                    prompt = label + " [" + currentValue + "]";
                }

                // Declare a variable (and give it a first value).
                string input = _view.Ask(prompt);
                // Check this condition; the block below runs only when it is true.
                if (edit && input == "")
                {
                    // Leave this method now.
                    return; // keep old value
                }

                // Try to run this code; if an error happens, jump to the catch block.
                try
                {
                    apply(input);
                    // Leave this method now.
                    return; // accepted
                }
                // Handle the error so the program does not crash.
                catch (ArgumentException ex)
                {
                    // Tell the view to print a message for the user.
                    _view.ShowError(ex.Message);
                }
            }
        }

        // Name, telephone and email (same for every role)
        private void AskCommonFields(Person person, bool edit)
        {
            // Ask the user for this field again and again until the value is accepted.
            AskField("Name", person.Name, edit, v => person.Name = v);
            AskField("Telephone", person.Telephone, edit, v => person.Telephone = v);

            AskField("Email", person.Email, edit, v =>
            {
                // Declare a variable (and give it a first value).
                string email = v.Trim();
                // Business rule: the email must not exist already (ignore this same person)
                InputHelper.ThrowIfError(_service.CheckEmailUnique(email, person.PersonID));
                person.Email = email;
            });
        }

        // Asks the extra fields. The right method is chosen by the real type of the object.
        private void AskRoleFields(Person person, bool edit)
        {
            // Check this condition; the block below runs only when it is true.
            if (person is Performer performer)
            {
                AskPerformerFields(performer, edit);
            }
            // Otherwise, check another condition.
            else if (person is Crew crew)
            {
                AskCrewFields(crew, edit);
            }
            // Otherwise, check another condition.
            else if (person is Vendor vendor)
            {
                AskVendorFields(vendor, edit);
            }
        }

        // Asks the fee and genres of a performer.
        private void AskPerformerFields(Performer performer, bool edit)
        {
            // Ask the user for this field again and again until the value is accepted.
            AskField("Fee (example 5000.00)", performer.Fee.ToString("0.00"), edit,
                v => performer.Fee = InputHelper.ParseDecimal(v));

            // Ask the user for this field again and again until the value is accepted.
            AskField("Genres (exactly " + PersonService.RequiredGenreCount + ", separated by commas)",
                string.Join(", ", performer.Genres), edit,
                v =>
                {
                    List<string> genres = InputHelper.ParseList(v);
                    // Ask the business layer (service) to do the work.
                    InputHelper.ThrowIfError(_service.CheckGenres(genres));
                    performer.SetGenres(genres);
                });
        }

        // Asks the rate, employment type and weekly hours of a crew member.
        private void AskCrewFields(Crew crew, bool edit)
        {
            // Ask the user for this field again and again until the value is accepted.
            AskField("Hourly rate (example 18.50)", crew.HourlyRate.ToString("0.00"), edit,
                v => crew.HourlyRate = InputHelper.ParseDecimal(v));

            // Ask the user for this field again and again until the value is accepted.
            AskField("Employment type (FullTime or PartTime)", crew.EmploymentType, edit,
                v => crew.EmploymentType = v);

            // Weekly hours depend on the employment type, so we repeat until the pair is valid
            string error;
            // Do-while loop: run the block at least once, then repeat while the condition is true.
            do
            {
                // Ask the user for this field again and again until the value is accepted.
                AskField("Weekly hours (FullTime 25-40, PartTime 1-24)", crew.WeeklyHours.ToString(), edit,
                    v => crew.WeeklyHours = InputHelper.ParseInt(v));

                // Ask the business layer (service) to do the work.
                error = _service.CheckHours(crew.EmploymentType, crew.WeeklyHours);
                // Check this condition; the block below runs only when it is true.
                if (error != "")
                {
                    // Tell the view to print a message for the user.
                    _view.ShowError(error);
                }
            }
            // Keep repeating while the condition is true.
            while (error != "");
        }

        // Asks the stall name and product categories of a vendor.
        private void AskVendorFields(Vendor vendor, bool edit)
        {
            // Ask the user for this field again and again until the value is accepted.
            AskField("Stall name", vendor.StallName, edit, v => vendor.StallName = v);

            AskField("Product categories (exactly " + PersonService.RequiredCategoryCount + ", separated by commas)",
                string.Join(", ", vendor.Categories), edit,
                v =>
                {
                    List<string> categories = InputHelper.ParseList(v);
                    // Ask the business layer (service) to do the work.
                    InputHelper.ThrowIfError(_service.CheckCategories(categories));
                    vendor.SetCategories(categories);
                });
        }
    }
}
