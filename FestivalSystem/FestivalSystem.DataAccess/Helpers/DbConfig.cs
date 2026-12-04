namespace FestivalSystem.DataAccess.Helpers
{
    // Centralized SQL Server database connection configuration
    public static class DbConfig
    {
        // Connection string specifying server address, database name, and credentials
        public const string ConnectionString =
            "Server=192.168.88.135,1433;" +
            "Database=FestivalManagement;" +
            "User Id=sa;" +
            "Password=Fest!val2026;" +
            "Encrypt=False;" +
            "TrustServerCertificate=True;" +
            "Connect Timeout=10;";
    }
}