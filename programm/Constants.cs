using SQLite;

namespace Conda_AI
{

    /// <summary>
    /// Provides constant values and settings used for configuration and access.
    /// </summary>
    /// <remarks>This class contains constants for the database filename, access flags, and the computed
    /// database path. It is intended to centralize configuration values for consistent usage across
    /// the application.</remarks>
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
