class Program
{
    private const int InitialCapacity = 2;
    private const int ExpandFactor = 2;
    private const char QuoteChar = '"';
    private const string Prompt = "> ";

    private const string HelpCommand = "help";
    private const string ProfileCommand = "profile";
    private const string AddCommand = "add";
    private const string ViewCommand = "view";
    private const string ExitCommand = "exit";

    private static string firstName = "";
    private static string lastName = "";
    private static int birthYear;

    private static string[] todos = new string[InitialCapacity];
    private static int todoCount;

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
                ViewTodos();
                break;
            default:
                Console.WriteLine("Неизвестная команда. Введите help");
                break;
        }
    }

    static void ReadProfile()
    {
        Console.Write("Введите имя: ");
        firstName = Console.ReadLine() ?? "";
        Console.Write("Введите фамилию: ");
        lastName = Console.ReadLine() ?? "";
        Console.Write("Введите год рождения: ");
        birthYear = int.Parse(Console.ReadLine() ?? "0");

        int age = DateTime.Now.Year - birthYear;
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
    }

    static void ShowHelp()
    {
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст\" - добавить задачу");
        Console.WriteLine("view - показать все задачи");
        Console.WriteLine("exit - выход");
    }

    static void ShowProfile()
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    static void AddTodo(string arguments)
    {
        string? text = ExtractQuotedText(arguments);
        if (text == null)
        {
            Console.WriteLine("Формат: add \"текст задачи\"");
            return;
        }

        if (todoCount == todos.Length)
        {
            ExpandArrays();
        }

        todos[todoCount] = text;
        todoCount++;
        Console.WriteLine("Задача добавлена");
    }

    static void ViewTodos()
    {
        for (int i = 0; i < todoCount; i++)
        {
            Console.WriteLine($"{i} {todos[i]}");
        }
    }

    static void ExpandArrays()
    {
        string[] newTodos = new string[todos.Length * ExpandFactor];
        for (int i = 0; i < todoCount; i++)
        {
            newTodos[i] = todos[i];
        }
        todos = newTodos;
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
}
