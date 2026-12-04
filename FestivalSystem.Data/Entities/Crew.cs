using System;

namespace FestivalSystem.Data.Entities
{
    /// <summary>
    /// MODEL: stage / sound / lighting / security / volunteer staff.
    /// The exact hour range for FullTime / PartTime is checked in the business layer (PersonService).
    /// </summary>
    public class Crew : Person
    {
        // A constant: a value that never changes while the program runs.
        public const string FullTime = "FullTime";
        public const string PartTime = "PartTime";

        // Private field: a variable hidden inside the class (encapsulation).
        private decimal _hourlyRate;
        private string _employmentType = FullTime;
        private int _weeklyHours;

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public override string Role
        {
            get { return "Crew"; }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public decimal HourlyRate
        {
            get { return _hourlyRate; }
            set
            {
                // Check this condition; the block below runs only when it is true.
                if (value < 0 || value > 99999999)
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Hourly rate must be between 0 and 99,999,999.");
                }
                _hourlyRate = value;
            }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public string EmploymentType
        {
            get { return _employmentType; }
            set
            {
                // Accept "fulltime", "FULLTIME", ... and store it in the official spelling
                if (value != null && value.Trim().ToLower() == "fulltime")
                {
                    _employmentType = FullTime;
                }
                // Otherwise, check another condition.
                else if (value != null && value.Trim().ToLower() == "parttime")
                {
                    _employmentType = PartTime;
                }
                // Otherwise (all conditions above were false) do this.
                else
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Employment type must be FullTime or PartTime.");
                }
            }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public int WeeklyHours
        {
            get { return _weeklyHours; }
            set
            {
                // Basic check only (a week of work never exceeds 40 in this system)
                if (value < 1 || value > 40)
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Weekly hours must be between 1 and 40.");
                }
                _weeklyHours = value;
            }
        }

        // POLYMORPHISM: Crew's own version of GetDetails
        public override string GetDetails()
        {
            // Send the result back to the code that called this method.
            return "Rate: " + _hourlyRate.ToString("0.00") + "/h | " + _employmentType + " | " + _weeklyHours + " hours/week";
        }

        // Checks that this object is complete; returns '' when OK or an error text.
        public override string Validate()
        {
            // Declare a variable (and give it a first value).
            string error = base.Validate();
            // Check this condition; the block below runs only when it is true.
            if (error != "") return error;
            if (_weeklyHours < 1) return "Weekly hours are missing.";
            // Send the result back to the code that called this method.
            return "";
        }
    }
}
