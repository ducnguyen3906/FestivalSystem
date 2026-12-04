using System;
using System.Collections.Generic;

namespace FestivalSystem.Data.Entities
{
    /// <summary>
    /// MODEL: an artist or DJ. Inherits Name/Telephone/Email from Person.
    /// A performer can have more than one genre.
    /// </summary>
    public class Performer : Person
    {
        // Private field: a variable hidden inside the class (encapsulation).
        private decimal _fee;
        private List<string> _genres = new List<string>();

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public override string Role
        {
            get { return "Performer"; }
        }

        // Property: other classes read / change this value through get / set; 'set' checks it first (encapsulation).
        public decimal Fee
        {
            get { return _fee; }
            set
            {
                // Check this condition; the block below runs only when it is true.
                if (value < 0 || value > 99999999)
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Fee must be between 0 and 99,999,999.");
                }
                _fee = value;
            }
        }

        // Other classes can read the genres but cannot change the list directly
        public IReadOnlyList<string> Genres
        {
            get { return _genres; }
        }

        // The only way to change genres: it checks every genre name first
        public void SetGenres(List<string> genres)
        {
            // Check this condition; the block below runs only when it is true.
            if (genres == null || genres.Count == 0)
            {
                // Reject the wrong value by throwing an error with a friendly message.
                throw new ArgumentException("Please enter at least one genre.");
            }
            // Repeat the block below once for every item in the list.
            foreach (string genre in genres)
            {
                // Check this condition; the block below runs only when it is true.
                if (string.IsNullOrWhiteSpace(genre) || genre.Length > 50)
                {
                    // Reject the wrong value by throwing an error with a friendly message.
                    throw new ArgumentException("Each genre must be 1-50 characters.");
                }
            }
            // Create a new object and keep it in a variable.
            _genres = new List<string>(genres); // keep our own copy
        }

        // POLYMORPHISM: Performer's own version of GetDetails
        public override string GetDetails()
        {
            // Send the result back to the code that called this method.
            return "Fee: " + _fee.ToString("0.00") + " | Genres: " + string.Join(", ", _genres);
        }

        // Checks that this object is complete; returns '' when OK or an error text.
        public override string Validate()
        {
            // Declare a variable (and give it a first value).
            string error = base.Validate();
            // Check this condition; the block below runs only when it is true.
            if (error != "") return error;
            if (_genres.Count == 0) return "A performer needs genres.";
            // Send the result back to the code that called this method.
            return "";
        }
    }
}
