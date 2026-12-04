namespace FestivalSystem.Data.Common
{
    /// <summary>
    /// The ONLY place where the database address and password are written.
    /// Change the Server / Password here if your Docker setup is different.
    /// </summary>
    public static class DbConfig
    {
        // Server=IP,PORT   -> put the IP address of your MacBook here (see README)
        // Password         -> the same password you used when you started the Docker container
        public const string ConnectionString =
            "Server=192.168.1.10,1433;" +
            "Database=FestivalDB;" +
            "User Id=sa;" +
            "Password=Fest!val2026;" +
            "Encrypt=False;" +
            "TrustServerCertificate=True;" +
            "Connect Timeout=10;";
    }
}
