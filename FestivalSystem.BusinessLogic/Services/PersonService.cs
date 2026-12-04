using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FestivalSystem.Data.Repositories;
using FestivalSystem.Data.Entities;

namespace FestivalSystem.BusinessLogic.Services
{
    /// <summary>
    /// BUSINESS LAYER: all the business rules live here
    /// (unique email, exactly 2 genres, exactly 3 categories, weekly hours range).
    /// Controllers / forms call this class; this class calls the repository.
    /// </summary>
    public class PersonService
    {
        // Change these numbers if your lecturer wants different rules
        public const int RequiredGenreCount = 2;
        public const int RequiredCategoryCount = 3;

        // Private field: a variable hidden inside the class (encapsulation).
        private readonly PersonRepository _repository;

        // Constructor: receives the repository this service will use.
        public PersonService(PersonRepository repository)
        {
            _repository = repository;
        }

        // ------------------------------------------------------------------
        // Small checks: each one returns "" when OK, or an error message.
        // The screens call these while the user is typing, to give fast feedback.
        // ------------------------------------------------------------------

        // Business rule: an email can only be used once.
        public string CheckEmailUnique(string email, int personId)
        {
            // Check this condition; the block below runs only when it is true.
            if (_repository.EmailExists(email, personId))
            {
                // Send the result back to the code that called this method.
                return "This email already exists. Please use another email.";
            }
            // Send the result back to the code that called this method.
            return "";
        }

        // Business rule: FullTime = 25-40 hours, PartTime = 1-24 hours.
        public string CheckHours(string employmentType, int hours)
        {
            // Check this condition; the block below runs only when it is true.
            if (employmentType == Crew.FullTime)
            {
                // Check this condition; the block below runs only when it is true.
                if (hours < 25 || hours > 40) return "FullTime weekly hours must be between 25 and 40.";
            }
            // Otherwise, check another condition.
            else if (employmentType == Crew.PartTime)
            {
                // Check this condition; the block below runs only when it is true.
                if (hours < 1 || hours > 24) return "PartTime weekly hours must be between 1 and 24.";
            }
            // Otherwise (all conditions above were false) do this.
            else
            {
                // Send the result back to the code that called this method.
                return "Employment type must be FullTime or PartTime.";
            }
            // Send the result back to the code that called this method.
            return "";
        }

        // Business rule: a performer must have the required number of genres.
        public string CheckGenres(IReadOnlyList<string> genres)
        {
            // Check this condition; the block below runs only when it is true.
            if (genres == null || genres.Count != RequiredGenreCount)
            {
                // Send the result back to the code that called this method.
                return "A performer must have exactly " + RequiredGenreCount + " genres.";
            }
            // Send the result back to the code that called this method.
            return "";
        }

        // Business rule: a vendor must have the required number of categories.
        public string CheckCategories(IReadOnlyList<string> categories)
        {
            // Check this condition; the block below runs only when it is true.
            if (categories == null || categories.Count != RequiredCategoryCount)
            {
                // Send the result back to the code that called this method.
                return "A vendor must have exactly " + RequiredCategoryCount + " product categories.";
            }
            // Send the result back to the code that called this method.
            return "";
        }

        // Runs every rule for one person. Returns "" when everything is fine.
        private string ValidateAll(Person person)
        {
            // Declare a variable (and give it a first value).
            string error = person.Validate();
            // Check this condition; the block below runs only when it is true.
            if (error != "") return error;

            error = CheckEmailUnique(person.Email, person.PersonID);
            // Check this condition; the block below runs only when it is true.
            if (error != "") return error;

            error = "";
            // Check this condition; the block below runs only when it is true.
            if (person is Performer performer)
            {
                error = CheckGenres(performer.Genres);
            }
            // Otherwise, check another condition.
            else if (person is Crew crew)
            {
                error = CheckHours(crew.EmploymentType, crew.WeeklyHours);
            }
            // Otherwise, check another condition.
            else if (person is Vendor vendor)
            {
                error = CheckCategories(vendor.Categories);
            }
            // Send the result back to the code that called this method.
            return error;
        }

        // ------------------------------------------------------------------
        // Main operations. "out string message" gives the screen a text to show.
        // ------------------------------------------------------------------

        // Validates and saves a new person.
        public bool Add(Person person, out string message)
        {
            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // Declare a variable (and give it a first value).
                string error = ValidateAll(person);
                // Check this condition; the block below runs only when it is true.
                if (error != "")
                {
                    message = error;
                    // Send the result back to the code that called this method.
                    return false;
                }

                // Ask the data access layer (repository) to talk to the database.
                int newId = _repository.Insert(person);
                person.PersonID = newId;
                message = "Record added successfully (PersonID = " + newId + ").";
                // Send the result back to the code that called this method.
                return true;
            }
            // Handle the error so the program does not crash.
            catch (Exception ex)
            {
                message = "Database error: " + ex.Message;
                // Send the result back to the code that called this method.
                return false;
            }
        }

        // Changes an existing person (all tables) in one transaction.
        public bool Update(Person person, out string message)
        {
            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // Declare a variable (and give it a first value).
                string error = ValidateAll(person);
                // Check this condition; the block below runs only when it is true.
                if (error != "")
                {
                    message = error;
                    // Send the result back to the code that called this method.
                    return false;
                }

                // Ask the data access layer (repository) to talk to the database.
                bool found = _repository.Update(person);
                // Check this condition; the block below runs only when it is true.
                if (!found)
                {
                    message = "No record found with ID " + person.PersonID + ".";
                    // Send the result back to the code that called this method.
                    return false;
                }
                message = "Record updated successfully.";
                // Send the result back to the code that called this method.
                return true;
            }
            // Handle the error so the program does not crash.
            catch (Exception ex)
            {
                message = "Database error: " + ex.Message;
                // Send the result back to the code that called this method.
                return false;
            }
        }

        // Removes a person; the database cascades the delete to the child tables.
        public bool Delete(int personId, out string message)
        {
            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // Ask the data access layer (repository) to talk to the database.
                bool deleted = _repository.Delete(personId);
                // Check this condition; the block below runs only when it is true.
                if (!deleted)
                {
                    message = "No record found with ID " + personId + ".";
                    // Send the result back to the code that called this method.
                    return false;
                }
                message = "Record deleted successfully.";
                // Send the result back to the code that called this method.
                return true;
            }
            // Handle the error so the program does not crash.
            catch (Exception ex)
            {
                message = "Database error: " + ex.Message;
                // Send the result back to the code that called this method.
                return false;
            }
        }

        // ------------------------------------------------------------------
        // Reading
        // ------------------------------------------------------------------

        // Gets every person from the database.
        public List<Person> GetAll()
        {
            // Send the result back to the code that called this method.
            return _repository.GetAll();
        }

        // Gets only the people with the given role.
        public List<Person> GetByRole(string role)
        {
            // Send the result back to the code that called this method.
            return _repository.GetByRole(role);
        }

        // Gets one person by PersonID, or null when it does not exist.
        public Person GetById(int personId)
        {
            // Send the result back to the code that called this method.
            return _repository.GetById(personId);
        }

        // Extension feature 1: partial search by name or email
        public List<Person> Search(string text)
        {
            // Check this condition; the block below runs only when it is true.
            if (string.IsNullOrWhiteSpace(text))
            {
                // Send the result back to the code that called this method.
                return _repository.GetAll();
            }
            // Send the result back to the code that called this method.
            return _repository.Search(text.Trim());
        }

        // Extension feature 2: export a list of people to a CSV file (opens in Excel)
        public bool ExportToCsv(List<Person> people, string filePath, out string message)
        {
            // Try to run this code; if an error happens, jump to the catch block.
            try
            {
                // 'using' closes the resource (connection / command / reader) automatically when the block ends.
                using (StreamWriter writer = new StreamWriter(filePath, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine("PersonID,Name,Telephone,Email,Role,Details");
                    // Repeat the block below once for every item in the list.
                    foreach (Person person in people)
                    {
                        writer.WriteLine(person.PersonID + "," +
                                         CsvText(person.Name) + "," +
                                         CsvText(person.Telephone) + "," +
                                         CsvText(person.Email) + "," +
                                         CsvText(person.Role) + "," +
                                         CsvText(person.GetDetails()));
                    }
                }
                message = "Exported " + people.Count + " record(s) to: " + filePath;
                // Send the result back to the code that called this method.
                return true;
            }
            // Handle the error so the program does not crash.
            catch (Exception ex)
            {
                message = "Could not write the file: " + ex.Message;
                // Send the result back to the code that called this method.
                return false;
            }
        }

        // Puts text inside quotes so commas in the text do not break the CSV columns
        private string CsvText(string text)
        {
            // Send the result back to the code that called this method.
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
    }
}
