Console.WriteLine("Работу выполнили два аккаунта Ушакова");

Console.Write("Введите имя: ");
string firstName = Console.ReadLine();
Console.Write("Введите фамилию: ");
string lastName = Console.ReadLine();
Console.Write("Введите год рождения: ");
int birthYear = int.Parse(Console.ReadLine());
int age = DateTime.Now.Year - birthYear;
Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

Console.WriteLine("Введите help, чтобы увидеть список команд");
string[] todos = new string[2];
int todoCount = 0;
while (true)
{
    Console.Write("> ");
    string input = Console.ReadLine();

    if (input == "help")
    {
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст\" - добавить задачу");
        Console.WriteLine("view - показать все задачи");
        Console.WriteLine("exit - выход");
    }
    else if (input.StartsWith("add "))
    {
        string[] parts = input.Split('"');
        if (parts.Length < 2 || parts[1] == "")
        {
            Console.WriteLine("Формат: add \"текст задачи\"");
            continue;
        }
	if (todoCount == todos.Length)
        {
            string[] newTodos = new string[todos.Length * 2];
            for (int i = 0; i < todos.Length; i++)
            {
                newTodos[i] = todos[i];
            }
            todos = newTodos;
        }
        todos[todoCount] = parts[1];
        todoCount++;
        Console.WriteLine("Задача добавлена");
    }
    else if (input == "view")
    {
        for (int i = 0; i < todos.Length; i++)
        {
            if (todos[i] != null)
            {
                Console.WriteLine($"{i + 1}. {todos[i]}");
            }
        }
    }
    else if (input == "exit")
    {
        break;
    }
    else if (input == "profile")
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }
    else
    {
        Console.WriteLine("Неизвестная команда. Введите help");
    }
}
