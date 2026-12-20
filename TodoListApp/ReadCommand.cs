class ReadCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }

    public void Execute()
    {
        if (!TodoList.IsValidIndex(Index))
        {
            Console.WriteLine("Неверный индекс задачи");
            return;
        }

        Console.WriteLine($"Задача {Index}:");
        Console.WriteLine(TodoList.GetItem(Index).GetFullInfo());
    }
}
