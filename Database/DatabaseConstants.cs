namespace Atlas.Database;

public static class DatabaseConstants
{
    public const string DatabaseFileName = "atlas.db3";

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
}