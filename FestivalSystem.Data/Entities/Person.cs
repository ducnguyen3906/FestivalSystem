using System;
using System.Text.RegularExpressions;
using FestivalSystem.Data.Common;

namespace FestivalSystem.Data.Entities
{
    /// <summary>
    /// MODEL: base class for everybody in the festival.
    /// INHERITANCE: Performer, Crew and Vendor all inherit from Person.
    /// ENCAPSULATION: fields are private; the properties check the value before saving it.
    /// </summary>
    public abstract class Person
    {
        // Private fields (hidden from other classes)
        private string _name = "";
        private string _telephone = "";
        private string _email = "";

        // Set by the database when the record is saved
        public int PersonID { get; set; }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public string Name
        {
            get { return _name; }
            set
            {
                // Check this condition; the block below runs only when it is true.
                if (string.IsNullOrWhiteSpace(value))
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Name cannot be empty.");
                }
                // Check this condition; the block below runs only when it is true.
                if (value.Trim().Length > 100)
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Name is too long (maximum 100 characters).");
                }
                _name = value.Trim();
            }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public string Telephone
        {
            get { return _telephone; }
            set
            {
                // Only digits, spaces and + - ( ) are allowed, 7 to 20 characters
                if (string.IsNullOrWhiteSpace(value) ||
                    !Regex.IsMatch(value.Trim(), @"^[0-9+\-\s()]{7,20}$"))
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Telephone must be 7-20 characters (digits, spaces, + - ( ) only).");
                }
                _telephone = value.Trim();
            }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public string Email
        {
            get { return _email; }
            set
            {
                // Check this condition; the block below runs only when it is true.
                if (value == null || !InputHelper.IsValidEmail(value.Trim()))
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Email is not valid. Example: name@example.com");
                }
                _email = value.Trim();
            }
        }

        // POLYMORPHISM: every child class gives its own answer to these two members
        public abstract string Role { get; }
        public abstract string GetDetails();

        // Basic completeness check. Child classes override it and add their own checks.
        public virtual string Validate()
        {
            // Check this condition; the block below runs only when it is true.
            if (string.IsNullOrWhiteSpace(_name)) return "Name cannot be empty.";
            if (string.IsNullOrWhiteSpace(_telephone)) return "Telephone cannot be empty.";
            if (string.IsNullOrWhiteSpace(_email)) return "Email cannot be empty.";
            // Send the result back to the code that called this method.
            return "";
        }

        // Text version of this object (useful for debugging).
        public override string ToString()
        {
            // Send the result back to the code that called this method.
            return "[" + PersonID + "] " + Name + " (" + Role + ") - " + Telephone + " - " + Email + " - " + GetDetails();
        }
    }
}
