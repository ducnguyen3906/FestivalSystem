using FestivalSystem.DataAccess.Helpers;
using FestivalSystem.DataAccess.Models;
using FestivalSystem.DataAccess.Repositories;
using System.Numerics;

namespace FestivalSystem.Business.Controllers
{
    // Business logic layer handling validation, rules, and data persistence
    public class ParticipantController
    {
        public const int RequiredGenreCount = 2;
        public const int RequiredCategoryCount = 3;

        private readonly ParticipantRepository _repository;

        public ParticipantController()
        {
            _repository = new ParticipantRepository();
        }

        // Create methods for each participant role
        public bool CreatePerformer(string fullName, string phone, string email,
                                    string fee, string genres, out string message)
        {
            return Save(() => MakePerformer(0, fullName, phone, email, fee, genres), true, out message);
        }

        public bool CreateCrew(string fullName, string phone, string email,
                               string hourlyRate, string employmentType, string weeklyHours, out string message)
        {
            return Save(() => MakeCrew(0, fullName, phone, email, hourlyRate, employmentType, weeklyHours), true, out message);
        }

        public bool CreateVendor(string fullName, string phone, string email,
                                 string stallName, string categories, out string message)
        {
            return Save(() => MakeVendor(0, fullName, phone, email, stallName, categories), true, out message);
        }

        // Update methods for existing records
        public bool UpdatePerformer(int id, string fullName, string phone, string email,
                                    string fee, string genres, out string message)
        {
            return Save(() => MakePerformer(id, fullName, phone, email, fee, genres), false, out message);
        }

        public bool UpdateCrew(int id, string fullName, string phone, string email,
                               string hourlyRate, string employmentType, string weeklyHours, out string message)
        {
            return Save(() => MakeCrew(id, fullName, phone, email, hourlyRate, employmentType, weeklyHours), false, out message);
        }

        public bool UpdateVendor(int id, string fullName, string phone, string email,
                                 string stallName, string categories, out string message)
        {
            return Save(() => MakeVendor(id, fullName, phone, email, stallName, categories), false, out message);
        }

        // Delete a participant record by ID
        public bool Delete(int id, out string message)
        {
            try
            {
                bool deleted = _repository.Delete(id);
                if (!deleted)
                {
                    message = "No record found with ID " + id + ".";
                    return false;
                }
                message = "Record deleted successfully.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Database error: " + ex.Message;
                return false;
            }
        }

        // Read and search operations
        public List<Participant> GetAll()
        {
            return _repository.GetAll();
        }

        public List<Participant> GetByRole(string roleName)
        {
            return _repository.GetByRole(roleName);
        }

        public Participant GetById(int id)
        {
            return _repository.GetById(id);
        }

        public List<Participant> Search(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return _repository.GetAll();
            }
            return _repository.Search(text.Trim());
        }

        // Factory methods to map raw text inputs into domain models
        private Performer MakePerformer(int id, string fullName, string phone, string email,
                                        string fee, string genres)
        {
            Performer performer = new Performer();
            performer.Id = id;
            performer.FullName = fullName;
            performer.Telephone = phone;
            performer.Email = email;
            performer.Fee = TextHelper.ParseDecimal(fee);
            performer.SetGenres(TextHelper.ParseList(genres));
            return performer;
        }

        private CrewMember MakeCrew(int id, string fullName, string phone, string email,
                                    string hourlyRate, string employmentType, string weeklyHours)
        {
            CrewMember crew = new CrewMember();
            crew.Id = id;
            crew.FullName = fullName;
            crew.Telephone = phone;
            crew.Email = email;
            crew.HourlyRate = TextHelper.ParseDecimal(hourlyRate);
            crew.EmploymentType = employmentType;
            crew.WeeklyHours = TextHelper.ParseInt(weeklyHours);
            return crew;
        }

        private Vendor MakeVendor(int id, string fullName, string phone, string email,
                                  string stallName, string categories)
        {
            Vendor vendor = new Vendor();
            vendor.Id = id;
            vendor.FullName = fullName;
            vendor.Telephone = phone;
            vendor.Email = email;
            vendor.StallName = stallName;
            vendor.SetCategories(TextHelper.ParseList(categories));
            return vendor;
        }

        // Shared pipeline to build, validate, and save a participant
        private bool Save(Func<Participant> build, bool isNew, out string message)
        {
            try
            {
                Participant participant = build();

                string error = CheckRules(participant);
                if (error != "")
                {
                    message = error;
                    return false;
                }

                if (isNew)
                {
                    participant.Id = _repository.Create(participant);
                    message = "Record added successfully (ID = " + participant.Id + ").";
                    return true;
                }

                bool found = _repository.Update(participant);
                if (!found)
                {
                    message = "No record found with ID " + participant.Id + ".";
                    return false;
                }
                message = "Record updated successfully.";
                return true;
            }
            catch (ArgumentException ex)
            {
                message = ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                message = "Database error: " + ex.Message;
                return false;
            }
        }

        // Validates entity constraints, email uniqueness, and role-specific business rules
        private string CheckRules(Participant participant)
        {
            string error = participant.Validate();
            if (error != "") return error;

            if (_repository.EmailExists(participant.Email, participant.Id))
            {
                return "This email already exists. Please use another email.";
            }

            if (participant is Performer performer)
            {
                if (performer.Genres.Count != RequiredGenreCount)
                {
                    return "A performer must have exactly " + RequiredGenreCount + " genres.";
                }
            }
            else if (participant is CrewMember crew)
            {
                if (crew.EmploymentType == CrewMember.FullTime && (crew.WeeklyHours < 25 || crew.WeeklyHours > 40))
                {
                    return "FullTime weekly hours must be between 25 and 40.";
                }
                if (crew.EmploymentType == CrewMember.PartTime && (crew.WeeklyHours < 1 || crew.WeeklyHours > 24))
                {
                    return "PartTime weekly hours must be between 1 and 24.";
                }
            }
            else if (participant is Vendor vendor)
            {
                if (vendor.Categories.Count != RequiredCategoryCount)
                {
                    return "A vendor must have exactly " + RequiredCategoryCount + " product categories.";
                }
            }
            return "";
        }
    }
}