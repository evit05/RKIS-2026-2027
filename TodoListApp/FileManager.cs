using System.Globalization;

static class FileManager
{
    private const char CsvSeparator = ';';
    private const string DateFormat = "yyyy-MM-ddTHH:mm:ss";
    private const char QuoteChar = (char)34;
    private const char BackslashChar = (char)92;
    private const char NewLineChar = (char)10;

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
        if (lines.Length < 3)
        {
            return null;
        }

        if (!int.TryParse(lines[2].Trim(), out int birthYear))
        {
            return null;
        }

        return new Profile(lines[0], lines[1], birthYear);
    }

    public static void SaveTodos(TodoList todos, string filePath)
    {
        EnsureParentDirectory(filePath);

        string[] lines = new string[todos.Count];
        for (int i = 0; i < todos.Count; i++)
        {
            TodoItem item = todos[i];
            string status = item.Status.ToString();
            string date = item.LastUpdate.ToString(DateFormat, CultureInfo.InvariantCulture);
            lines[i] = $"{i}{CsvSeparator}{EscapeCsv(item.Text)}{CsvSeparator}{status}{CsvSeparator}{date}";
        }

        File.WriteAllLines(filePath, lines);
    }

    public static TodoList LoadTodos(string filePath)
    {
        TodoList todos = new TodoList();
        if (!File.Exists(filePath))
        {
            return todos;
        }

        foreach (string line in File.ReadAllLines(filePath))
        {
            TodoItem? item = ParseTodoLine(line);
            if (item != null)
            {
                todos.Add(item);
            }
        }

        return todos;
    }

    private static TodoItem? ParseTodoLine(string line)
    {
        int last = line.LastIndexOf(CsvSeparator);
        if (last <= 0)
        {
            return null;
        }

        int prev = line.LastIndexOf(CsvSeparator, last - 1);
        if (prev <= 0)
        {
            return null;
        }

        int first = line.IndexOf(CsvSeparator);
        if (first >= prev)
        {
            return null;
        }

        string text = UnescapeCsv(line.Substring(first + 1, prev - first - 1));
        string statusText = ConvertLegacyStatus(line.Substring(prev + 1, last - prev - 1));
        string dateText = line.Substring(last + 1);

        TodoStatus status;
        try
        {
            status = Enum.Parse<TodoStatus>(statusText);
        }
        catch (ArgumentException)
        {
            return null;
        }

        if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime lastUpdate))
        {
            return null;
        }

        return new TodoItem(text, status, lastUpdate);
    }

    private static string ConvertLegacyStatus(string statusText)
    {
        if (statusText == "true")
        {
            return nameof(TodoStatus.Completed);
        }

        if (statusText == "false")
        {
            return nameof(TodoStatus.NotStarted);
        }

        return statusText;
    }

    private static string EscapeCsv(string text)
    {
        string quote = QuoteChar.ToString();
        string doubleQuote = quote + quote;
        string escapedNewLine = BackslashChar.ToString() + "n";

        string escaped = text.Replace(quote, doubleQuote)
            .Replace(NewLineChar.ToString(), escapedNewLine);
        return quote + escaped + quote;
    }

    private static string UnescapeCsv(string text)
    {
        string quote = QuoteChar.ToString();
        string doubleQuote = quote + quote;
        string escapedNewLine = BackslashChar.ToString() + "n";

        if (text.Length >= 2 && text[0] == QuoteChar && text[text.Length - 1] == QuoteChar)
        {
            text = text.Substring(1, text.Length - 2);
        }

        return text.Replace(escapedNewLine, NewLineChar.ToString())
            .Replace(doubleQuote, quote);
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
