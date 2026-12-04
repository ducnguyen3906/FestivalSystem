namespace FestivalSystem.DataAccess.Models
{
    // Represents festival staff members with hourly pay, employment type, and weekly hours
    public class CrewMember : Participant
    {
        public const string FullTime = "FullTime";
        public const string PartTime = "PartTime";

        private decimal _hourlyRate;
        private string _employmentType = FullTime;
        private int _weeklyHours;

        public override string RoleName
        {
            get { return "Crew"; }
        }

        // Validates and stores the hourly wage rate
        public decimal HourlyRate
        {
            get { return _hourlyRate; }
            set
            {
                if (value < 0 || value > 99999999)
                {
                    throw new ArgumentException("Hourly rate must be between 0 and 99,999,999.");
                }
                _hourlyRate = value;
            }
        }

        // Normalizes and validates FullTime or PartTime employment status
        public string EmploymentType
        {
            get { return _employmentType; }
            set
            {
                if (value != null && value.Trim().ToLower() == "fulltime")
                {
                    _employmentType = FullTime;
                }
                else if (value != null && value.Trim().ToLower() == "parttime")
                {
                    _employmentType = PartTime;
                }
                else
                {
                    throw new ArgumentException("Employment type must be FullTime or PartTime.");
                }
            }
        }

        // Validates weekly working hours within the system maximum
        public int WeeklyHours
        {
            get { return _weeklyHours; }
            set
            {
                if (value < 1 || value > 40)
                {
                    throw new ArgumentException("Weekly hours must be between 1 and 40.");
                }
                _weeklyHours = value;
            }
        }

        // Formats crew-specific details for console display
        public override string GetDetails()
        {
            return "Rate: " + _hourlyRate.ToString("0.00") + "/h | " + _employmentType + " | " + _weeklyHours + " hours/week";
        }

        // Ensures base participant fields and weekly hours are properly populated
        public override string Validate()
        {
            string error = base.Validate();
            if (error != "") return error;
            if (_weeklyHours < 1) return "Weekly hours are missing.";
            return "";
        }
    }
}