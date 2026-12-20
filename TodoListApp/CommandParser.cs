static class CommandParser
{
    private const char QuoteChar = '"';

    private const string HelpName = "help";
    private const string ProfileName = "profile";
    private const string AddName = "add";
    private const string ViewName = "view";
    private const string ReadName = "read";
    private const string DeleteName = "delete";
    private const string UpdateName = "update";
    private const string StatusName = "status";
    private const string ExitName = "exit";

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

    public static ICommand Parse(string inputString, TodoList todoList, Profile profile)
    {
        string[] parts = inputString.Trim().Split(' ', 2);
        string name = parts[0];
        string arguments = parts.Length > 1 ? parts[1] : "";

        switch (name)
        {
            case HelpName:
                return new HelpCommand();
            case ExitName:
                return new ExitCommand();
            case ProfileName:
                return new ProfileCommand { Profile = profile };
            case AddName:
                return ParseAdd(arguments, todoList);
            case ViewName:
                return ParseView(arguments, todoList);
            case ReadName:
                return ParseRead(arguments, todoList);
            case DeleteName:
                return ParseDelete(arguments, todoList);
            case UpdateName:
                return ParseUpdate(arguments, todoList);
	    case StatusName:
                return ParseStatus(arguments, todoList);
            default:
                return CreateError("Неизвестная команда. Введите help");
        }
    }

    private static ICommand ParseAdd(string arguments, TodoList todoList)
    {
        string flagsPart = arguments.Split(QuoteChar)[0];
        bool isMultiline = HasFlag(flagsPart, MultilineFlag, MultilineShortFlag)
            || HasFlag(flagsPart, MultilineAltFlag, MultilineShortFlag);

        if (isMultiline)
        {
            return new AddCommand { TodoList = todoList, IsMultiline = true };
        }

        string? text = ExtractQuotedText(arguments);
        if (text == null)
        {
            return CreateError("Формат: add \"текст задачи\" или add --multiline");
        }

        return new AddCommand { TodoList = todoList, Text = text };
    }

    private static ICommand ParseView(string arguments, TodoList todoList)
    {
        bool showAll = HasFlag(arguments, AllFlag, AllShortFlag);

        return new ViewCommand
        {
            TodoList = todoList,
            ShowIndex = showAll || HasFlag(arguments, IndexFlag, IndexShortFlag),
            ShowStatus = showAll || HasFlag(arguments, StatusFlag, StatusShortFlag),
            ShowDate = showAll || HasFlag(arguments, DateFlag, DateShortFlag)
        };
    }

    private static ICommand ParseRead(string arguments, TodoList todoList)
    {
        if (!int.TryParse(arguments.Trim(), out int index))
        {
            return CreateError("Формат: read <индекс>");
        }

        return new ReadCommand { TodoList = todoList, Index = index };
    }


    private static ICommand ParseDelete(string arguments, TodoList todoList)
    {
        if (!int.TryParse(arguments.Trim(), out int index))
        {
            return CreateError("Формат: delete <индекс>");
        }

        return new DeleteCommand { TodoList = todoList, Index = index };
    }

    private static ICommand ParseUpdate(string arguments, TodoList todoList)
    {
        string[] parts = arguments.Split(' ', 2);
        string? newText = ExtractQuotedText(parts.Length > 1 ? parts[1] : "");

        if (!int.TryParse(parts[0].Trim(), out int index) || newText == null)
        {
            return CreateError("Формат: update <индекс> \"новый текст\"");
        }

        return new UpdateCommand { TodoList = todoList, Index = index, NewText = newText };
    }

    private static ICommand ParseStatus(string arguments, TodoList todoList)
    {
        string format = "Формат: status <индекс> <notstarted|inprogress|completed|postponed|failed>";
        string[] parts = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2)
        {
            return CreateError(format);
        }

        if (!int.TryParse(parts[0], out int index))
        {
            return CreateError(format);
        }

        if (!Enum.TryParse<TodoStatus>(parts[1], true, out TodoStatus status))
        {
            return CreateError(format);
        }

        if (!Enum.IsDefined(status))
        {
            return CreateError(format);
        }

        return new StatusCommand { TodoList = todoList, Index = index, Status = status };
    }

    private static ErrorCommand CreateError(string message)
    {
        return new ErrorCommand { Message = message };
    }

    private static string? ExtractQuotedText(string text)
    {
        string[] parts = text.Split(QuoteChar);
        if (parts.Length < 2 || parts[1] == "")
        {
            return null;
        }
        return parts[1];
    }

    private static bool HasFlag(string arguments, string longFlag, char shortFlag)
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
