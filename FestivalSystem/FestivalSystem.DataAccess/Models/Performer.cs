namespace FestivalSystem.DataAccess.Models
{
    // Represents a festival artist or DJ with performance fee and music genres
    public class Performer : Participant
    {
        private decimal _fee;
        private List<string> _genres = new List<string>();

        public override string RoleName
        {
            get { return "Performer"; }
        }

        // Validates and stores the performance fee
        public decimal Fee
        {
            get { return _fee; }
            set
            {
                if (value < 0 || value > 99999999)
                {
                    throw new ArgumentException("Fee must be between 0 and 99,999,999.");
                }
                _fee = value;
            }
        }

        // Exposes genres as a read-only list to protect internal state
        public IReadOnlyList<string> Genres
        {
            get { return _genres; }
        }

        // Validates genre names and stores a defensive copy
        public void SetGenres(List<string> genres)
        {
            if (genres == null || genres.Count == 0)
            {
                throw new ArgumentException("Please enter at least one genre.");
            }
            foreach (string genre in genres)
            {
                if (string.IsNullOrWhiteSpace(genre) || genre.Length > 50)
                {
                    throw new ArgumentException("Each genre must be 1-50 characters.");
                }
            }
            _genres = new List<string>(genres);
        }

        // Formats performer-specific details for console display
        public override string GetDetails()
        {
            return "Fee: " + _fee.ToString("0.00") + " | Genres: " + string.Join(", ", _genres);
        }

        // Ensures base participant fields and at least one genre are present
        public override string Validate()
        {
            string error = base.Validate();
            if (error != "") return error;
            if (_genres.Count == 0) return "A performer needs genres.";
            return "";
        }
    }
}