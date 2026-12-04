using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using FestivalSystem.Data.Common;
using FestivalSystem.Data.Entities;

namespace FestivalSystem.Data.Repositories
{
    /// <summary>
    /// DATA ACCESS LAYER: the ONLY class that contains SQL commands.
    /// The Views and Controllers never talk to the database directly.
    /// </summary>
    public class PersonRepository
    {
        // This SELECT joins the common table with the three role tables.
        // Columns of the other roles are NULL, we only read the ones that match the Role.
        private const string BaseSelect =
            "SELECT p.PersonID, p.Name, p.Telephone, p.Email, p.Role, " +
            "       pf.Fee, c.HourlyRate, c.EmploymentType, c.WeeklyHours, v.StallName " +
            "FROM Person p " +
            "LEFT JOIN Performer pf ON pf.PersonID = p.PersonID " +
            "LEFT JOIN Crew c ON c.PersonID = p.PersonID " +
            "LEFT JOIN Vendor v ON v.PersonID = p.PersonID ";

        // Opens a new connection to SQL Server
        private SqlConnection OpenConnection()
        {
            // Create the connection object using the connection string.
            SqlConnection connection = new SqlConnection(DbConfig.ConnectionString);
            // Open the connection to the database.
            connection.Open();
            // Send the result back to the code that called this method.
            return connection;
        }

        // Runs an INSERT / UPDATE / DELETE command inside a transaction
        private int RunCommand(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
            {
                // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                cmd.Parameters.AddRange(parameters);
                // Send the result back to the code that called this method.
                return cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------------------------
        // READ methods
        // ------------------------------------------------------------------

        // Gets every person from the database.
        public List<Person> GetAll()
        {
            // Send the result back to the code that called this method.
            return Query("");
        }

        // Gets only the people with the given role.
        public List<Person> GetByRole(string role)
        {
            // Send the result back to the code that called this method.
            return Query("WHERE p.Role = @role", new SqlParameter("@role", role));
        }

        // Gets one person by PersonID, or null when it does not exist.
        public Person GetById(int personId)
        {
            List<Person> list = Query("WHERE p.PersonID = @id", new SqlParameter("@id", personId));
            // Check this condition; the block below runs only when it is true.
            if (list.Count == 0)
            {
                // Send the result back to the code that called this method.
                return null; // not found
            }
            // Send the result back to the code that called this method.
            return list[0];
        }

        // Partial match on name or email (extension feature)
        public List<Person> Search(string text)
        {
            // Send the result back to the code that called this method.
            return Query("WHERE (p.Name LIKE @text OR p.Email LIKE @text)",
                         new SqlParameter("@text", "%" + text + "%"));
        }

        // Returns true if another person already uses this email
        public bool EmailExists(string email, int excludePersonId)
        {
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlConnection conn = OpenConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Person WHERE Email = @email AND PersonID <> @id", conn))
            {
                // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@id", excludePersonId);
                // Run the SQL command and read the single value it returns.
                int count = (int)cmd.ExecuteScalar();
                // Send the result back to the code that called this method.
                return count > 0;
            }
        }

        // Shared reading code used by all the read methods above
        private List<Person> Query(string whereClause, params SqlParameter[] parameters)
        {
            // Create a new object and keep it in a variable.
            List<Person> people = new List<Person>();

            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlConnection conn = OpenConnection())
            {
                // Step 1: read the main rows
                string sql = BaseSelect + whereClause + " ORDER BY p.PersonID";
                // 'using' closes the resource (connection / command / reader) automatically when the block ends.
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                    cmd.Parameters.AddRange(parameters);
                    // 'using' closes the resource (connection / command / reader) automatically when the block ends.
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Go through the result rows one by one.
                        while (reader.Read())
                        {
                            people.Add(ReadPerson(reader));
                        }
                    }
                }

                // Step 2: load the genres / categories of each person (link tables)
                foreach (Person person in people)
                {
                    // Check this condition; the block below runs only when it is true.
                    if (person is Performer performer)
                    {
                        List<string> genres = GetGenres(conn, performer.PersonID);
                        // Check this condition; the block below runs only when it is true.
                        if (genres.Count > 0) performer.SetGenres(genres);
                    }
                    // Otherwise, check another condition.
                    else if (person is Vendor vendor)
                    {
                        List<string> categories = GetCategories(conn, vendor.PersonID);
                        // Check this condition; the block below runs only when it is true.
                        if (categories.Count > 0) vendor.SetCategories(categories);
                    }
                }
            }
            // Send the result back to the code that called this method.
            return people;
        }

        // Turns the current database row into a Performer, Crew or Vendor object
        private Person ReadPerson(SqlDataReader reader)
        {
            // Declare a variable (and give it a first value).
            string role = (string)reader["Role"];
            Person person;

            // Check this condition; the block below runs only when it is true.
            if (role == "Performer")
            {
                // Create a new object and keep it in a variable.
                Performer performer = new Performer();
                performer.Fee = (decimal)reader["Fee"];
                person = performer;
            }
            // Otherwise, check another condition.
            else if (role == "Crew")
            {
                // Create a new object and keep it in a variable.
                Crew crew = new Crew();
                crew.HourlyRate = (decimal)reader["HourlyRate"];
                crew.EmploymentType = (string)reader["EmploymentType"];
                crew.WeeklyHours = (int)reader["WeeklyHours"];
                person = crew;
            }
            // Otherwise (all conditions above were false) do this.
            else
            {
                // Create a new object and keep it in a variable.
                Vendor vendor = new Vendor();
                vendor.StallName = (string)reader["StallName"];
                person = vendor;
            }

            // Fields common to everybody
            person.PersonID = (int)reader["PersonID"];
            person.Name = (string)reader["Name"];
            person.Telephone = (string)reader["Telephone"];
            person.Email = (string)reader["Email"];
            // Send the result back to the code that called this method.
            return person;
        }

        // Reads the genre names of one performer from the link table.
        private List<string> GetGenres(SqlConnection conn, int personId)
        {
            // Create a new object and keep it in a variable.
            List<string> names = new List<string>();
            string sql = "SELECT g.GenreName FROM PerformerGenre pg " +
                         "JOIN Genre g ON g.GenreID = pg.GenreID " +
                         "WHERE pg.PersonID = @id ORDER BY g.GenreName";
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                cmd.Parameters.AddWithValue("@id", personId);
                // 'using' closes the resource (connection / command / reader) automatically when the block ends.
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Go through the result rows one by one.
                    while (reader.Read())
                    {
                        names.Add(reader.GetString(0));
                    }
                }
            }
            // Send the result back to the code that called this method.
            return names;
        }

        // Reads the category names of one vendor from the link table.
        private List<string> GetCategories(SqlConnection conn, int personId)
        {
            // Create a new object and keep it in a variable.
            List<string> names = new List<string>();
            string sql = "SELECT c.CategoryName FROM VendorCategory vc " +
                         "JOIN ProductCategory c ON c.CategoryID = vc.CategoryID " +
                         "WHERE vc.PersonID = @id ORDER BY c.CategoryName";
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                cmd.Parameters.AddWithValue("@id", personId);
                // 'using' closes the resource (connection / command / reader) automatically when the block ends.
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Go through the result rows one by one.
                    while (reader.Read())
                    {
                        names.Add(reader.GetString(0));
                    }
                }
            }
            // Send the result back to the code that called this method.
            return names;
        }

        // ------------------------------------------------------------------
        // WRITE methods
        // ------------------------------------------------------------------

        // Saves a new person and returns the new PersonID.
        // A transaction means: either EVERYTHING is saved, or nothing is.
        public int Insert(Person person)
        {
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                // Try to run this code; if an error happens, jump to the catch block.
                try
                {
                    // Declare a variable (and give it a first value).
                    int newId;
                    string sql = "INSERT INTO Person (Name, Telephone, Email, Role) " +
                                 "OUTPUT INSERTED.PersonID VALUES (@name, @tel, @email, @role)";
                    // 'using' closes the resource (connection / command / reader) automatically when the block ends.
                    using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
                    {
                        // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                        cmd.Parameters.AddWithValue("@name", person.Name);
                        cmd.Parameters.AddWithValue("@tel", person.Telephone);
                        cmd.Parameters.AddWithValue("@email", person.Email);
                        cmd.Parameters.AddWithValue("@role", person.Role);
                        // Run the SQL command and read the single value it returns.
                        newId = (int)cmd.ExecuteScalar();
                    }

                    InsertRoleDetails(conn, tx, person, newId);
                    // Save all changes of the transaction permanently.
                    tx.Commit();
                    // Send the result back to the code that called this method.
                    return newId;
                }
                // Handle the error so the program does not crash.
                catch
                {
                    // Undo all changes of the transaction because something failed.
                    tx.Rollback();
                    // Pass the original error up to the caller.
                    throw; // pass the error up to the service
                }
            }
        }

        // Updates an existing person. Returns false if the PersonID does not exist.
        public bool Update(Person person)
        {
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlConnection conn = OpenConnection())
            using (SqlTransaction tx = conn.BeginTransaction())
            {
                // Try to run this code; if an error happens, jump to the catch block.
                try
                {
                    int rows = RunCommand(conn, tx,
                        "UPDATE Person SET Name = @name, Telephone = @tel, Email = @email WHERE PersonID = @id",
                        new SqlParameter("@name", person.Name),
                        new SqlParameter("@tel", person.Telephone),
                        new SqlParameter("@email", person.Email),
                        new SqlParameter("@id", person.PersonID));

                    // Check this condition; the block below runs only when it is true.
                    if (rows == 0)
                    {
                        // Undo all changes of the transaction because something failed.
                        tx.Rollback();
                        // Send the result back to the code that called this method.
                        return false;
                    }

                    UpdateRoleDetails(conn, tx, person);
                    // Save all changes of the transaction permanently.
                    tx.Commit();
                    // Send the result back to the code that called this method.
                    return true;
                }
                // Handle the error so the program does not crash.
                catch
                {
                    // Undo all changes of the transaction because something failed.
                    tx.Rollback();
                    // Pass the original error up to the caller.
                    throw;
                }
            }
        }

        // Deletes a person. The ON DELETE CASCADE rules in the database
        // also remove the role row and the genre / category links.
        public bool Delete(int personId)
        {
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlConnection conn = OpenConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Person WHERE PersonID = @id", conn))
            {
                // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                cmd.Parameters.AddWithValue("@id", personId);
                // Run the SQL command that changes data (INSERT / UPDATE / DELETE).
                int rows = cmd.ExecuteNonQuery();
                // Send the result back to the code that called this method.
                return rows > 0;
            }
        }

        // ------------------------------------------------------------------
        // Helpers for the role-specific tables
        // ------------------------------------------------------------------

        // Saves the data that belongs only to this role.
        private void InsertRoleDetails(SqlConnection conn, SqlTransaction tx, Person person, int id)
        {
            // Check this condition; the block below runs only when it is true.
            if (person is Performer performer)
            {
                RunCommand(conn, tx, "INSERT INTO Performer (PersonID, Fee) VALUES (@id, @fee)",
                    new SqlParameter("@id", id), new SqlParameter("@fee", performer.Fee));
                SaveGenres(conn, tx, id, performer.Genres);
            }
            // Otherwise, check another condition.
            else if (person is Crew crew)
            {
                RunCommand(conn, tx,
                    "INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours) VALUES (@id, @rate, @type, @hours)",
                    new SqlParameter("@id", id), new SqlParameter("@rate", crew.HourlyRate),
                    new SqlParameter("@type", crew.EmploymentType), new SqlParameter("@hours", crew.WeeklyHours));
            }
            // Otherwise, check another condition.
            else if (person is Vendor vendor)
            {
                RunCommand(conn, tx, "INSERT INTO Vendor (PersonID, StallName) VALUES (@id, @stall)",
                    new SqlParameter("@id", id), new SqlParameter("@stall", vendor.StallName));
                SaveCategories(conn, tx, id, vendor.Categories);
            }
        }

        // Updates the data that belongs only to this role.
        private void UpdateRoleDetails(SqlConnection conn, SqlTransaction tx, Person person)
        {
            // Declare a variable (and give it a first value).
            int id = person.PersonID;
            // Check this condition; the block below runs only when it is true.
            if (person is Performer performer)
            {
                RunCommand(conn, tx, "UPDATE Performer SET Fee = @fee WHERE PersonID = @id",
                    new SqlParameter("@fee", performer.Fee), new SqlParameter("@id", id));
                // Easiest way to update links: delete the old ones, insert the new ones
                RunCommand(conn, tx, "DELETE FROM PerformerGenre WHERE PersonID = @id", new SqlParameter("@id", id));
                SaveGenres(conn, tx, id, performer.Genres);
            }
            // Otherwise, check another condition.
            else if (person is Crew crew)
            {
                RunCommand(conn, tx,
                    "UPDATE Crew SET HourlyRate = @rate, EmploymentType = @type, WeeklyHours = @hours WHERE PersonID = @id",
                    new SqlParameter("@rate", crew.HourlyRate), new SqlParameter("@type", crew.EmploymentType),
                    new SqlParameter("@hours", crew.WeeklyHours), new SqlParameter("@id", id));
            }
            // Otherwise, check another condition.
            else if (person is Vendor vendor)
            {
                RunCommand(conn, tx, "UPDATE Vendor SET StallName = @stall WHERE PersonID = @id",
                    new SqlParameter("@stall", vendor.StallName), new SqlParameter("@id", id));
                RunCommand(conn, tx, "DELETE FROM VendorCategory WHERE PersonID = @id", new SqlParameter("@id", id));
                SaveCategories(conn, tx, id, vendor.Categories);
            }
        }

        // Fills the link table PerformerGenre
        private void SaveGenres(SqlConnection conn, SqlTransaction tx, int personId, IReadOnlyList<string> genres)
        {
            // Repeat the block below once for every item in the list.
            foreach (string genre in genres)
            {
                // Declare a variable (and give it a first value).
                int genreId = GetOrCreateLookup(conn, tx, "Genre", "GenreID", "GenreName", genre);
                RunCommand(conn, tx, "INSERT INTO PerformerGenre (PersonID, GenreID) VALUES (@p, @g)",
                    new SqlParameter("@p", personId), new SqlParameter("@g", genreId));
            }
        }

        // Fills the link table VendorCategory
        private void SaveCategories(SqlConnection conn, SqlTransaction tx, int personId, IReadOnlyList<string> categories)
        {
            // Repeat the block below once for every item in the list.
            foreach (string category in categories)
            {
                // Declare a variable (and give it a first value).
                int categoryId = GetOrCreateLookup(conn, tx, "ProductCategory", "CategoryID", "CategoryName", category);
                RunCommand(conn, tx, "INSERT INTO VendorCategory (PersonID, CategoryID) VALUES (@p, @c)",
                    new SqlParameter("@p", personId), new SqlParameter("@c", categoryId));
            }
        }

        // Finds the ID of a genre / category by name. If it does not exist yet, creates it.
        // (table and column names are fixed text written by us, never typed by the user)
        private int GetOrCreateLookup(SqlConnection conn, SqlTransaction tx,
                                      string table, string idColumn, string nameColumn, string name)
        {
            // Declare a variable (and give it a first value).
            object found;
            string selectSql = "SELECT " + idColumn + " FROM " + table + " WHERE " + nameColumn + " = @name";
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlCommand cmd = new SqlCommand(selectSql, conn, tx))
            {
                // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                cmd.Parameters.AddWithValue("@name", name);
                // Run the SQL command and read the single value it returns.
                found = cmd.ExecuteScalar();
            }
            // Check this condition; the block below runs only when it is true.
            if (found != null)
            {
                // Send the result back to the code that called this method.
                return (int)found;
            }

            // Declare a variable (and give it a first value).
            string insertSql = "INSERT INTO " + table + " (" + nameColumn + ") OUTPUT INSERTED." + idColumn + " VALUES (@name)";
            // 'using' closes the resource (connection / command / reader) automatically when the block ends.
            using (SqlCommand cmd = new SqlCommand(insertSql, conn, tx))
            {
                // Add the value as a SQL parameter, so typed text cannot break the SQL (SQL injection).
                cmd.Parameters.AddWithValue("@name", name);
                // Send the result back to the code that called this method.
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
