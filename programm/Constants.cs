using SQLite;

namespace Conda_AI
{
    internal static class Constants
    {
        public const string DatabaseFilename = "CondaAIDatabase.db3";

        public const SQLiteOpenFlags DatabaseFlags =
        // open the database in read/write mode
        SQLiteOpenFlags.ReadWrite |
        // create the database if it doesn't exist
        SQLiteOpenFlags.Create |
        // enable multi-threaded database access
        SQLiteOpenFlags.SharedCache;

        public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}
