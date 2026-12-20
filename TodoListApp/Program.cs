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
