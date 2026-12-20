class HelpCommand : ICommand
{
    public void Execute()
    {
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст\" - добавить задачу");
        Console.WriteLine("add --multiline (-m) - многострочная задача, конец ввода: !end");
        Console.WriteLine("view - показать тексты задач");
        Console.WriteLine("view флаги: --index (-i), --status (-s), --update-date (-d), --all (-a), можно -is");
        Console.WriteLine("read <индекс> - показать задачу полностью");
	Console.WriteLine("status <индекс> <статус> - сменить статус: notstarted, inprogress, completed, postponed, failed");
        Console.WriteLine("delete <индекс> - удалить задачу");
        Console.WriteLine("update <индекс> \"текст\" - изменить задачу");
        Console.WriteLine("exit - выход");
    }
}
