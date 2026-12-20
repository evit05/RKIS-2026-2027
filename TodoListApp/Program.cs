using System.Text;
class Program
{
    private const int InitialCapacity = 2;
    private const int ExpandFactor = 2;
    private const char QuoteChar = '"';
    private const string Prompt = "> ";
    private const string DoneText = "сделано";
    private const string NotDoneText = "не сделано";
    private const string DateFormat = "dd.MM.yyyy HH:mm";
    private const string DoneCommand = "done";
    private const string DeleteCommand = "delete";
    private const string UpdateCommand = "update";

    private const string HelpCommand = "help";
    private const string ProfileCommand = "profile";
    private const string AddCommand = "add";
    private const string ViewCommand = "view";
    private const string ExitCommand = "exit";

    private static string firstName = "";
    private static string lastName = "";
    private static int birthYear;

    private static string[] todos = new string[InitialCapacity];
    private static bool[] statuses = new bool[InitialCapacity];
    private static DateTime[] dates = new DateTime[InitialCapacity];
    private static int todoCount;

    private const string MultilineFlag = "--multiline";
    private const char MultilineShortFlag = 'm';
    private const string IndexFlag = "--index";
    private const char IndexShortFlag = 'i';
    private const string StatusFlag = "--status";
    private const char StatusShortFlag = 's';
    private const string DateFlag = "--update-date";
    private const char DateShortFlag = 'd';
    private const string AllFlag = "--all";
    private const char AllShortFlag = 'a';
    private const string MultilineEnd = "!end";
    private const string ReadCommand = "read";

    private const int MaxViewLength = 30;
    private const int IndexWidth = 6;
    private const int TextWidth = MaxViewLength + 3;
    private const int StatusWidth = 14;
    private const int DateWidth = 16;
    private const string ColumnSeparator = " | ";
    private const int MinBirthYear = 1900;

    static void Main()
    {
        Console.WriteLine("Работу выполнили два аккаунта Ушакова");
        ReadProfile();
        Console.WriteLine("Введите help, чтобы увидеть список команд");

        while (true)
        {
            Console.Write(Prompt);
            string? input = Console.ReadLine();
            if (input == null)
            {
                break;
            }

            string[] parts = input.Split(' ', 2);
            string command = parts[0];
            string arguments = parts.Length > 1 ? parts[1] : "";

            if (command == ExitCommand)
            {
                break;
            }

            ExecuteCommand(command, arguments);
        }
    }

    static void ExecuteCommand(string command, string arguments)
    {
        switch (command)
        {
            case HelpCommand:
                ShowHelp();
                break;
            case ProfileCommand:
                ShowProfile();
                break;
            case AddCommand:
                AddTodo(arguments);
                break;
            case ViewCommand:
                ViewTodos(arguments);
                break;
	    case DoneCommand:
                DoneTodo(arguments);
                break;
	    case DeleteCommand:
                DeleteTodo(arguments);
                break;
	    case UpdateCommand:
                UpdateTodo(arguments);
                break;
	    case ReadCommand:
                ReadTodo(arguments);
                break;
            default:
                Console.WriteLine("Неизвестная команда. Введите help");
                break;
        }
    }

    static void ReadProfile()
    {
        firstName = ReadNonEmptyLine("Введите имя: ");
        lastName = ReadNonEmptyLine("Введите фамилию: ");
        birthYear = ReadBirthYear("Введите год рождения: ");

        int age = DateTime.Now.Year - birthYear;
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
    }

    static string ReadNonEmptyLine(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();
            if (line == null)
            {
                return "";
            }

            if (!string.IsNullOrWhiteSpace(line))
            {
                return line.Trim();
            }

            Console.WriteLine("Значение не может быть пустым");
        }
    }

    static int ReadBirthYear(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();
            if (line == null)
            {
                return 0;
            }

            if (int.TryParse(line.Trim(), out int year)
                && year >= MinBirthYear && year <= DateTime.Now.Year)
            {
                return year;
            }

            Console.WriteLine("Введите корректный год рождения");
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст\" - добавить задачу");
        Console.WriteLine("add --multiline (-m) - многострочная задача, конец ввода: !end");
        Console.WriteLine("view - показать тексты задач");
        Console.WriteLine("view флаги: --index (-i), --status (-s), --update-date (-d), --all (-a), можно -is");
        Console.WriteLine("read <индекс> - показать задачу полностью");
        Console.WriteLine("done <индекс> - отметить выполненной");
        Console.WriteLine("delete <индекс> - удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" - изменить задачу");
        Console.WriteLine("exit - выход");
    }

    static void ShowProfile()
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    static void AddTodo(string arguments)
    {
        string flagsPart = arguments.Split(QuoteChar)[0];
        string? text;

        if (HasFlag(flagsPart, MultilineFlag, MultilineShortFlag))
        {
            text = ReadMultilineText();
        }
        else
        {
            text = ExtractQuotedText(arguments);
        }

        if (text == null)
        {
            Console.WriteLine("Формат: add \"текст задачи\" или add --multiline");
            return;
        }

        AddTodoItem(text);
    }

    static void AddTodoItem(string text)
    {
        if (todoCount == todos.Length)
        {
            ExpandArrays();
        }

        todos[todoCount] = text;
        statuses[todoCount] = false;
        dates[todoCount] = DateTime.Now;
        todoCount++;
        Console.WriteLine("Задача добавлена");
    }

    static string? ReadMultilineText()
    {
        Console.WriteLine($"Вводите строки задачи, для завершения введите {MultilineEnd}");
        StringBuilder builder = new StringBuilder();

        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null || line == MultilineEnd)
            {
                break;
            }

            if (builder.Length > 0)
            {
                builder.Append(' ');
            }
            builder.Append(line);
        }

        string result = builder.ToString();
        return result == "" ? null : result;
    }

    static void ViewTodos(string arguments)
    {
        bool showAll = HasFlag(arguments, AllFlag, AllShortFlag);
        bool showIndex = showAll || HasFlag(arguments, IndexFlag, IndexShortFlag);
        bool showStatus = showAll || HasFlag(arguments, StatusFlag, StatusShortFlag);
        bool showDate = showAll || HasFlag(arguments, DateFlag, DateShortFlag);

        if (todoCount == 0)
        {
            Console.WriteLine("Список задач пуст");
            return;
        }

        string header = BuildRow("Индекс", "Задача", "Статус", "Обновлено",
            showIndex, showStatus, showDate);
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        for (int i = 0; i < todoCount; i++)
        {
            string statusText = statuses[i] ? DoneText : NotDoneText;
            string row = BuildRow(i.ToString(), ShortenText(todos[i]), statusText,
                dates[i].ToString(DateFormat), showIndex, showStatus, showDate);
            Console.WriteLine(row);
        }
    }

    static string BuildRow(string index, string text, string status, string date,
        bool showIndex, bool showStatus, bool showDate)
    {
        string row = "";

        if (showIndex)
        {
            row += index.PadRight(IndexWidth) + ColumnSeparator;
        }

        row += text.PadRight(TextWidth);

        if (showStatus)
        {
            row += ColumnSeparator + status.PadRight(StatusWidth);
        }

        if (showDate)
        {
            row += ColumnSeparator + date.PadRight(DateWidth);
        }

        return row;
    }

    static string ShortenText(string? text)
    {
        if (text == null)
        {
            return "";
        }

        string singleLine = text.Replace(' ', ' ');
        if (singleLine.Length > MaxViewLength)
        {
            return singleLine.Substring(0, MaxViewLength) + "...";
        }
        return singleLine;
    }

    static void DoneTodo(string arguments)
    {
        if (!TryParseIndex(arguments, out int index))
        {
            return;
        }

        statuses[index] = true;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача отмечена выполненной");
    }

    static void DeleteTodo(string arguments)
    {
        if (!TryParseIndex(arguments, out int index))
        {
            return;
        }

        for (int i = index; i < todoCount - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        todoCount--;
        todos[todoCount] = "";
        statuses[todoCount] = false;
        dates[todoCount] = default;
        Console.WriteLine("Задача удалена");
    }

    static void UpdateTodo(string arguments)
    {
        string[] parts = arguments.Split(' ', 2);
        if (!TryParseIndex(parts[0], out int index))
        {
            return;
        }

        string? newText = ExtractQuotedText(parts.Length > 1 ? parts[1] : "");
        if (newText == null)
        {
            Console.WriteLine("Формат: update <индекс> \"новый текст\"");
            return;
        }

        todos[index] = newText;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача обновлена");
    }

    static void ReadTodo(string arguments)
    {
        if (!TryParseIndex(arguments.Trim(), out int index))
        {
            return;
        }

        string statusText = statuses[index] ? DoneText : NotDoneText;
        Console.WriteLine($"Задача {index}:");
        Console.WriteLine(todos[index]);
        Console.WriteLine($"Статус: {statusText}");
        Console.WriteLine($"Изменена: {dates[index].ToString(DateFormat)}");
    }

    static bool TryParseIndex(string? text, out int index)
    {
        index = -1;

        if (!string.IsNullOrWhiteSpace(text)
            && int.TryParse(text.Trim(), out index)
            && index >= 0 && index < todoCount)
        {
            return true;
        }

        Console.WriteLine("Неверный индекс задачи");
        return false;
    }

    static void ExpandArrays()
    {
        int newSize = todos.Length * ExpandFactor;
        string[] newTodos = new string[newSize];
        bool[] newStatuses = new bool[newSize];
        DateTime[] newDates = new DateTime[newSize];

        for (int i = 0; i < todoCount; i++)
        {
            newTodos[i] = todos[i];
            newStatuses[i] = statuses[i];
            newDates[i] = dates[i];
        }

        todos = newTodos;
        statuses = newStatuses;
        dates = newDates;
    }

    static string? ExtractQuotedText(string text)
    {
        string[] parts = text.Split(QuoteChar);
        if (parts.Length < 2 || parts[1] == "")
        {
            return null;
        }
        return parts[1];
    }

    static bool HasFlag(string arguments, string longFlag, char shortFlag)
    {
        string[] tokens = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string token in tokens)
        {
            if (token == longFlag)
            {
                return true;
            }

            bool isShortGroup = token.StartsWith("-") && !token.StartsWith("--");
            if (isShortGroup && token.Contains(shortFlag))
            {
                return true;
            }
        }
        return false;
    }
}
