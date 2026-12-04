using System;
using System.Collections.Generic;

namespace FestivalSystem.Data.Entities
{
    /// <summary>
    /// MODEL: a food or merchandise stall.
    /// The vendor's own "Name" is inherited; StallName is the name of the stall.
    /// A vendor can have more than one product category.
    /// </summary>
    public class Vendor : Person
    {
        // Private field: a variable hidden inside the class (encapsulation).
        private string _stallName = "";
        private List<string> _categories = new List<string>();

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public override string Role
        {
            get { return "Vendor"; }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public string StallName
        {
            get { return _stallName; }
            set
            {
                // Check this condition; the block below runs only when it is true.
                if (string.IsNullOrWhiteSpace(value))
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Stall name cannot be empty.");
                }
                // Check this condition; the block below runs only when it is true.
                if (value.Trim().Length > 100)
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Stall name is too long (maximum 100 characters).");
                }
                _stallName = value.Trim();
            }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public IReadOnlyList<string> Categories
        {
            get { return _categories; }
        }

        // Replaces the list of categories after checking every item.
        public void SetCategories(List<string> categories)
        {
            // Check this condition; the block below runs only when it is true.
            if (categories == null || categories.Count == 0)
            {
                // Reject the wrong value by throwing an error with a friendly message.
                throw new ArgumentException("Please enter at least one product category.");
            }
            // Repeat the block below once for every item in the list.
            foreach (string category in categories)
            {
                // Check this condition; the block below runs only when it is true.
                if (string.IsNullOrWhiteSpace(category) || category.Length > 50)
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Each category must be 1-50 characters.");
                }
            }
            // Create a new object and keep it in a variable.
            _categories = new List<string>(categories);
        }

        // POLYMORPHISM: Vendor's own version of GetDetails
        public override string GetDetails()
        {
            // Send the result back to the code that called this method.
            return "Stall: " + _stallName + " | Categories: " + string.Join(", ", _categories);
        }

        // Checks that this object is complete; returns '' when OK or an error text.
        public override string Validate()
        {
            // Declare a variable (and give it a first value).
            string error = base.Validate();
            // Check this condition; the block below runs only when it is true.
            if (error != "") return error;
            if (_stallName == "") return "Stall name cannot be empty.";
            if (_categories.Count == 0) return "A vendor needs product categories.";
            // Send the result back to the code that called this method.
            return "";
        }
    }
}
