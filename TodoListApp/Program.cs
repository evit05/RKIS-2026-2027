using System.Text;

class Program
{
    private const char QuoteChar = '"';
    private const string Prompt = "> ";
    private const int MinBirthYear = 1900;
    private const string MultilineEnd = "!end";

    private const string HelpCommand = "help";
    private const string ProfileCommand = "profile";
    private const string AddCommand = "add";
    private const string ViewCommand = "view";
    private const string ReadCommand = "read";
    private const string DoneCommand = "done";
    private const string DeleteCommand = "delete";
    private const string UpdateCommand = "update";
    private const string ExitCommand = "exit";

    private const string MultilineFlag = "--multiline";
    private const string MultilineAltFlag = "--multi-line";
    private const char MultilineShortFlag = 'm';
    private const string IndexFlag = "--index";
    private const char IndexShortFlag = 'i';
    private const string StatusFlag = "--status";
    private const char StatusShortFlag = 's';
    private const string DateFlag = "--update-date";
    private const char DateShortFlag = 'd';
    private const string AllFlag = "--all";
    private const char AllShortFlag = 'a';

    private static TodoList todoList = new TodoList();
    private static Profile? profile;

    static void Main()
    {
        Console.WriteLine("Работу выполнили два аккаунта Ушакова");
        profile = ReadProfile();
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
            case ReadCommand:
                ReadTodo(arguments);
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
            default:
                Console.WriteLine("Неизвестная команда. Введите help");
                break;
        }
    }

    static Profile ReadProfile()
    {
        string firstName = ReadNonEmptyLine("Введите имя: ");
        string lastName = ReadNonEmptyLine("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        Profile newProfile = new Profile(firstName, lastName, birthYear);
        Console.WriteLine($"Добавлен пользователь {newProfile.GetInfo()}");
        return newProfile;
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
        if (profile == null)
        {
            Console.WriteLine("Профиль не задан");
            return;
        }

        Console.WriteLine(profile.GetInfo());
    }

    static void AddTodo(string arguments)
    {
        string flagsPart = arguments.Split(QuoteChar)[0];
        string? text;

        if (HasFlag(flagsPart, MultilineFlag, MultilineShortFlag)
            || HasFlag(flagsPart, MultilineAltFlag, MultilineShortFlag))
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

        todoList.Add(new TodoItem(text));
        Console.WriteLine("Задача добавлена");
    }

    static string? ReadMultilineText()
    {
        Console.WriteLine($"Вводите строки задачи, для завершения введите {MultilineEnd}");
        StringBuilder builder = new StringBuilder();

        while (true)
        {
            Console.Write(Prompt);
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

        todoList.View(showIndex, showStatus, showDate);
    }

    static void ReadTodo(string arguments)
    {
        if (!TryParseIndex(arguments, out int index))
        {
            return;
        }

        TodoItem item = todoList.GetItem(index);
        Console.WriteLine($"Задача {index}:");
        Console.WriteLine(item.GetFullInfo());
    }

    static void DoneTodo(string arguments)
    {
        if (!TryParseIndex(arguments, out int index))
        {
            return;
        }

        TodoItem item = todoList.GetItem(index);
        item.MarkDone();
        Console.WriteLine("Задача отмечена выполненной");
    }

    static void DeleteTodo(string arguments)
    {
        if (!TryParseIndex(arguments, out int index))
        {
            return;
        }

        todoList.Delete(index);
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

        TodoItem item = todoList.GetItem(index);
        item.UpdateText(newText);
        Console.WriteLine("Задача обновлена");
    }

    static bool TryParseIndex(string? text, out int index)
    {
        index = -1;

        if (!string.IsNullOrWhiteSpace(text)
            && int.TryParse(text.Trim(), out index)
            && index >= 0 && index < todoList.Count)
        {
            return true;
        }

        Console.WriteLine("Неверный индекс задачи");
        return false;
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
