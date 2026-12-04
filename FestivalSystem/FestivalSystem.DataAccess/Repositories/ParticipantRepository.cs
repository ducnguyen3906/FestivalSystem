using Microsoft.Data.SqlClient;
using FestivalSystem.DataAccess.Helpers;
using FestivalSystem.DataAccess.Models;

namespace FestivalSystem.DataAccess.Repositories
{
    // Data access layer handling all SQL Server CRUD operations and transactions
    public class ParticipantRepository
    {
        // Base query joining common participant fields with role-specific tables
        private const string BaseSelect =
            "SELECT p.Id, p.FullName, p.Telephone, p.Email, r.[Name] AS RoleName, " +
            "       pf.Fee, cr.HourlyRate, cr.EmploymentType, cr.WeeklyHours, vn.StallName " +
            "FROM Participant p " +
            "JOIN ParticipantRole r ON r.Id = p.RoleId " +
            "LEFT JOIN PerformerInfo pf ON pf.ParticipantId = p.Id " +
            "LEFT JOIN CrewInfo cr ON cr.ParticipantId = p.Id " +
            "LEFT JOIN VendorInfo vn ON vn.ParticipantId = p.Id ";

        // Opens and returns an active SQL Server connection
        private SqlConnection OpenConnection()
        {
            SqlConnection connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            return connection;
        }

        // Executes a parameterized non-query SQL command within a transaction
        private int RunCommand(SqlConnection conn, SqlTransaction tx, string query, params SqlParameter[] parameters)
        {
            using (SqlCommand command = new SqlCommand(query, conn, tx))
            {
                command.Parameters.AddRange(parameters);
                return command.ExecuteNonQuery();
            }
        }

        // Read operations
        public List<Participant> GetAll()
        {
            return Query("");
        }

        public List<Participant> GetByRole(string roleName)
        {
            return Query("WHERE r.[Name] = @role", new SqlParameter("@role", roleName));
        }

        public Participant GetById(int id)
        {
            List<Participant> list = Query("WHERE p.Id = @id", new SqlParameter("@id", id));
            if (list.Count == 0)
            {
                return null;
            }
            return list[0];
        }

        // Searches participants by partial name or email match
        public List<Participant> Search(string text)
        {
            return Query("WHERE (p.FullName LIKE @text OR p.Email LIKE @text)",
                         new SqlParameter("@text", "%" + text + "%"));
        }

        // Checks if an email is already registered to another participant
        public bool EmailExists(string email, int excludeId)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT COUNT(*) FROM Participant WHERE Email = @email AND Id <> @id", conn))
            {
                command.Parameters.AddWithValue("@email", email);
                command.Parameters.AddWithValue("@id", excludeId);
                int count = (int)command.ExecuteScalar();
                return count > 0;
            }
        }

        // Executes filtered participant queries and populates associated genres/categories
        private List<Participant> Query(string whereClause, params SqlParameter[] parameters)
        {
            List<Participant> results = new List<Participant>();

            using (SqlConnection conn = OpenConnection())
            {
                string query = BaseSelect + whereClause + " ORDER BY p.Id";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddRange(parameters);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add(ReadParticipant(reader));
                        }
                    }
                }

                foreach (Participant participant in results)
                {
                    if (participant is Performer performer)
                    {
                        List<string> genres = GetGenres(conn, performer.Id);
                        if (genres.Count > 0) performer.SetGenres(genres);
                    }
                    else if (participant is Vendor vendor)
                    {
                        List<string> categories = GetCategories(conn, vendor.Id);
                        if (categories.Count > 0) vendor.SetCategories(categories);
                    }
                }
            }
            return results;
        }

        // Maps a database row into the corresponding concrete Participant subclass
        private Participant ReadParticipant(SqlDataReader reader)
        {
            string roleName = (string)reader["RoleName"];
            Participant participant;

            if (roleName == "Performer")
            {
                Performer performer = new Performer();
                performer.Fee = (decimal)reader["Fee"];
                participant = performer;
            }
            else if (roleName == "Crew")
            {
                CrewMember crew = new CrewMember();
                crew.HourlyRate = (decimal)reader["HourlyRate"];
                crew.EmploymentType = (string)reader["EmploymentType"];
                crew.WeeklyHours = (int)reader["WeeklyHours"];
                participant = crew;
            }
            else
            {
                Vendor vendor = new Vendor();
                vendor.StallName = (string)reader["StallName"];
                participant = vendor;
            }

            participant.Id = (int)reader["Id"];
            participant.FullName = (string)reader["FullName"];
            participant.Telephone = (string)reader["Telephone"];
            participant.Email = (string)reader["Email"];
            return participant;
        }

        // Retrieves ordered genre names for a performer
        private List<string> GetGenres(SqlConnection conn, int participantId)
        {
            List<string> names = new List<string>();
            string query = "SELECT g.[Name] FROM PerformerGenre pg " +
                           "JOIN Genre g ON g.Id = pg.GenreId " +
                           "WHERE pg.ParticipantId = @id ORDER BY g.[Name]";
            using (SqlCommand command = new SqlCommand(query, conn))
            {
                command.Parameters.AddWithValue("@id", participantId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        names.Add(reader.GetString(0));
                    }
                }
            }
            return names;
        }

        // Retrieves ordered product category names for a vendor
        private List<string> GetCategories(SqlConnection conn, int participantId)
        {
            List<string> names = new List<string>();
            string query = "SELECT c.[Name] FROM VendorCategory vc " +
                           "JOIN ProductCategory c ON c.Id = vc.CategoryId " +
                           "WHERE vc.ParticipantId = @id ORDER BY c.[Name]";
            using (SqlCommand command = new SqlCommand(query, conn))
            {
                command.Parameters.AddWithValue("@id", participantId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        names.Add(reader.GetString(0));
                    }
                }
            }
            return names;
        }

        // Inserts a new participant and role-specific records within a transaction
        public int Create(Participant participant)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                try
                {
                    int newId;
                    string query = "INSERT INTO Participant (FullName, Telephone, Email, RoleId) " +
                                   "OUTPUT INSERTED.Id " +
                                   "VALUES (@name, @tel, @email, (SELECT Id FROM ParticipantRole WHERE [Name] = @role))";
                    using (SqlCommand command = new SqlCommand(query, conn, tx))
                    {
                        command.Parameters.AddWithValue("@name", participant.FullName);
                        command.Parameters.AddWithValue("@tel", participant.Telephone);
                        command.Parameters.AddWithValue("@email", participant.Email);
                        command.Parameters.AddWithValue("@role", participant.RoleName);
                        newId = (int)command.ExecuteScalar();
                    }

                    InsertRoleDetails(conn, tx, participant, newId);
                    tx.Commit();
                    return newId;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // Updates base and role-specific participant records within a transaction
        public bool Update(Participant participant)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                try
                {
                    int rows = RunCommand(conn, tx,
                        "UPDATE Participant SET FullName = @name, Telephone = @tel, Email = @email WHERE Id = @id",
                        new SqlParameter("@name", participant.FullName),
                        new SqlParameter("@tel", participant.Telephone),
                        new SqlParameter("@email", participant.Email),
                        new SqlParameter("@id", participant.Id));

                    if (rows == 0)
                    {
                        tx.Rollback();
                        return false;
                    }

                    UpdateRoleDetails(conn, tx, participant);
                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        // Deletes a participant by ID (cascades to child tables via database constraints)
        public bool Delete(int id)
        {
            using (SqlConnection conn = OpenConnection())
            using (SqlCommand command = new SqlCommand("DELETE FROM Participant WHERE Id = @id", conn))
            {
                command.Parameters.AddWithValue("@id", id);
                int rows = command.ExecuteNonQuery();
                return rows > 0;
            }
        }

        // Inserts role-specific details and junction table links
        private void InsertRoleDetails(SqlConnection conn, SqlTransaction tx, Participant participant, int id)
        {
            if (participant is Performer performer)
            {
                RunCommand(conn, tx, "INSERT INTO PerformerInfo (ParticipantId, Fee) VALUES (@id, @fee)",
                    new SqlParameter("@id", id), new SqlParameter("@fee", performer.Fee));
                SaveGenres(conn, tx, id, performer.Genres);
            }
            else if (participant is CrewMember crew)
            {
                RunCommand(conn, tx,
                    "INSERT INTO CrewInfo (ParticipantId, HourlyRate, EmploymentType, WeeklyHours) VALUES (@id, @rate, @type, @hours)",
                    new SqlParameter("@id", id), new SqlParameter("@rate", crew.HourlyRate),
                    new SqlParameter("@type", crew.EmploymentType), new SqlParameter("@hours", crew.WeeklyHours));
            }
            else if (participant is Vendor vendor)
            {
                RunCommand(conn, tx, "INSERT INTO VendorInfo (ParticipantId, StallName) VALUES (@id, @stall)",
                    new SqlParameter("@id", id), new SqlParameter("@stall", vendor.StallName));
                SaveCategories(conn, tx, id, vendor.Categories);
            }
        }

        // Updates role-specific details and refreshes junction table links
        private void UpdateRoleDetails(SqlConnection conn, SqlTransaction tx, Participant participant)
        {
            int id = participant.Id;
            if (participant is Performer performer)
            {
                RunCommand(conn, tx, "UPDATE PerformerInfo SET Fee = @fee WHERE ParticipantId = @id",
                    new SqlParameter("@fee", performer.Fee), new SqlParameter("@id", id));
                RunCommand(conn, tx, "DELETE FROM PerformerGenre WHERE ParticipantId = @id", new SqlParameter("@id", id));
                SaveGenres(conn, tx, id, performer.Genres);
            }
            else if (participant is CrewMember crew)
            {
                RunCommand(conn, tx,
                    "UPDATE CrewInfo SET HourlyRate = @rate, EmploymentType = @type, WeeklyHours = @hours WHERE ParticipantId = @id",
                    new SqlParameter("@rate", crew.HourlyRate), new SqlParameter("@type", crew.EmploymentType),
                    new SqlParameter("@hours", crew.WeeklyHours), new SqlParameter("@id", id));
            }
            else if (participant is Vendor vendor)
            {
                RunCommand(conn, tx, "UPDATE VendorInfo SET StallName = @stall WHERE ParticipantId = @id",
                    new SqlParameter("@stall", vendor.StallName), new SqlParameter("@id", id));
                RunCommand(conn, tx, "DELETE FROM VendorCategory WHERE ParticipantId = @id", new SqlParameter("@id", id));
                SaveCategories(conn, tx, id, vendor.Categories);
            }
        }

        // Links a performer to their genres in the junction table
        private void SaveGenres(SqlConnection conn, SqlTransaction tx, int participantId, IReadOnlyList<string> genres)
        {
            foreach (string genre in genres)
            {
                int genreId = GetOrCreateLookup(conn, tx, "Genre", genre);
                RunCommand(conn, tx, "INSERT INTO PerformerGenre (ParticipantId, GenreId) VALUES (@p, @g)",
                    new SqlParameter("@p", participantId), new SqlParameter("@g", genreId));
            }
        }

        // Links a vendor to their product categories in the junction table
        private void SaveCategories(SqlConnection conn, SqlTransaction tx, int participantId, IReadOnlyList<string> categories)
        {
            foreach (string category in categories)
            {
                int categoryId = GetOrCreateLookup(conn, tx, "ProductCategory", category);
                RunCommand(conn, tx, "INSERT INTO VendorCategory (ParticipantId, CategoryId) VALUES (@p, @c)",
                    new SqlParameter("@p", participantId), new SqlParameter("@c", categoryId));
            }
        }

        // Retrieves an existing lookup ID by name or inserts a new record if not found
        private int GetOrCreateLookup(SqlConnection conn, SqlTransaction tx, string table, string name)
        {
            object found;
            using (SqlCommand command = new SqlCommand("SELECT Id FROM " + table + " WHERE [Name] = @name", conn, tx))
            {
                command.Parameters.AddWithValue("@name", name);
                found = command.ExecuteScalar();
            }
            if (found != null)
            {
                return (int)found;
            }

            using (SqlCommand command = new SqlCommand(
                "INSERT INTO " + table + " ([Name]) OUTPUT INSERTED.Id VALUES (@name)", conn, tx))
            {
                command.Parameters.AddWithValue("@name", name);
                return (int)command.ExecuteScalar();
            }
        }
    }
}