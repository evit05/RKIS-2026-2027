class Program
{
    private const string Prompt = "> ";
    private const int MinBirthYear = 1900;
    private const string DataDirName = "data";
    private const string ProfileFileName = "profile.txt";
    private const string TodoFileName = "todo.csv";

    public static readonly string DataDirPath =
        Path.Combine(Directory.GetCurrentDirectory(), DataDirName);
    public static readonly string ProfileFilePath = Path.Combine(DataDirPath, ProfileFileName);
    public static readonly string TodoFilePath = Path.Combine(DataDirPath, TodoFileName);

    static void Main()
    {
        Console.WriteLine("Работу выполнили два аккаунта Ушакова");

        FileManager.EnsureDataDirectory(DataDirPath);
        if (!File.Exists(ProfileFilePath))
        {
            File.WriteAllText(ProfileFilePath, "");
        }
        if (!File.Exists(TodoFilePath))
        {
            File.WriteAllText(TodoFilePath, "");
        }

        Profile? savedProfile = FileManager.LoadProfile(ProfileFilePath);
        Profile profile;
        if (savedProfile != null)
        {
            profile = savedProfile;
            Console.WriteLine($"Загружен пользователь {profile.GetInfo()}");
        }
        else
        {
            profile = ReadProfile();
            FileManager.SaveProfile(profile, ProfileFilePath);
        }

        TodoList todoList = FileManager.LoadTodos(TodoFilePath);
        Console.WriteLine($"Загружено задач: {todoList.Count}");
        Console.WriteLine("Введите help, чтобы увидеть список команд");

        while (true)
        {
            Console.Write(Prompt);
            string? input = Console.ReadLine();
            if (input == null)
            {
                break;
            }

            ICommand command = CommandParser.Parse(input, todoList, profile);
            if (command is ExitCommand)
            {
                break;
            }

            command.Execute();
        }
    }

    static Profile ReadProfile()
    {
        string firstName = ReadNonEmptyLine("Введите имя: ");
        string lastName = ReadNonEmptyLine("Введите фамилию: ");
        int birthYear = ReadBirthYear("Введите год рождения: ");

        Profile profile = new Profile(firstName, lastName, birthYear);
        Console.WriteLine($"Добавлен пользователь {profile.GetInfo()}");
        return profile;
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
}
