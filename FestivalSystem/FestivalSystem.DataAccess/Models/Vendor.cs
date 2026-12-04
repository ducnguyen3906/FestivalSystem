namespace FestivalSystem.DataAccess.Models
{
    // Represents a festival food or merchandise stall vendor with stall name and product categories
    public class Vendor : Participant
    {
        private string _stallName = "";
        private List<string> _categories = new List<string>();

        public override string RoleName
        {
            get { return "Vendor"; }
        }

        // Validates and trims the stall name within 100 characters
        public string StallName
        {
            get { return _stallName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Stall name cannot be empty.");
                }
                if (value.Trim().Length > 100)
                {
                    throw new ArgumentException("Stall name is too long (maximum 100 characters).");
                }
                _stallName = value.Trim();
            }
        }

        // Exposes product categories as a read-only list to protect internal state
        public IReadOnlyList<string> Categories
        {
            get { return _categories; }
        }

        // Validates category names and stores a defensive copy
        public void SetCategories(List<string> categories)
        {
            if (categories == null || categories.Count == 0)
            {
                throw new ArgumentException("Please enter at least one product category.");
            }
            foreach (string category in categories)
            {
                if (string.IsNullOrWhiteSpace(category) || category.Length > 50)
                {
                    throw new ArgumentException("Each category must be 1-50 characters.");
                }
            }
            _categories = new List<string>(categories);
        }

        // Formats vendor-specific details for console display
        public override string GetDetails()
        {
            return "Stall: " + _stallName + " | Categories: " + string.Join(", ", _categories);
        }

        // Ensures base participant fields, stall name, and at least one category are present
        public override string Validate()
        {
            string error = base.Validate();
            if (error != "") return error;
            if (_stallName == "") return "Stall name cannot be empty.";
            if (_categories.Count == 0) return "A vendor needs product categories.";
            return "";
        }
    }
}