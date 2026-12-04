using System.Text.RegularExpressions;
using FestivalSystem.DataAccess.Helpers;

namespace FestivalSystem.DataAccess.Models
{
    // Abstract base class defining shared properties and validation for all festival participants
    public abstract class Participant
    {
        private string _fullName = "";
        private string _telephone = "";
        private string _email = "";

        public int Id { get; set; }

        // Validates and trims full name within 100 characters
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be empty.");
                }
                if (value.Trim().Length > 100)
                {
                    throw new ArgumentException("Name is too long (maximum 100 characters).");
                }
                _fullName = value.Trim();
            }
        }

        // Validates phone format and length constraints
        public string Telephone
        {
            get { return _telephone; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) ||
                    !Regex.IsMatch(value.Trim(), @"^[0-9+\-\s()]{7,20}$"))
                {
                    throw new ArgumentException("Telephone must be 7-20 characters (digits, spaces, + - ( ) only).");
                }
                _telephone = value.Trim();
            }
        }

        // Validates email structure before assignment
        public string Email
        {
            get { return _email; }
            set
            {
                if (value == null || !TextHelper.IsValidEmail(value.Trim()))
                {
                    throw new ArgumentException("Email is not valid. Example: name@example.com");
                }
                _email = value.Trim();
            }
        }

        // Polymorphic members implemented by derived participant roles
        public abstract string RoleName { get; }
        public abstract string GetDetails();

        // Verifies that required common fields are populated
        public virtual string Validate()
        {
            if (string.IsNullOrWhiteSpace(_fullName)) return "Name cannot be empty.";
            if (string.IsNullOrWhiteSpace(_telephone)) return "Telephone cannot be empty.";
            if (string.IsNullOrWhiteSpace(_email)) return "Email cannot be empty.";
            return "";
        }
    }
}