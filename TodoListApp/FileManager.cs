using System.Globalization;

static class FileManager
{
    private const char CsvSeparator = ';';
    private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";

    public static void EnsureDataDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    public static void SaveProfile(Profile profile, string filePath)
    {
        EnsureParentDirectory(filePath);

        string[] lines =
        {
            profile.FirstName,
            profile.LastName,
            profile.BirthYear.ToString()
        };
        File.WriteAllLines(filePath, lines);
    }

    public static Profile? LoadProfile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length < 3 || !int.TryParse(lines[2].Trim(), out int birthYear))
        {
            return null;
        }

        return new Profile(lines[0], lines[1], birthYear);
    }

    private static void EnsureParentDirectory(string filePath)
    {
        string? dirPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dirPath))
        {
            EnsureDataDirectory(dirPath);
        }
    }
}
