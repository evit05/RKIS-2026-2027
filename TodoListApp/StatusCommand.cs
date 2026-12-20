class StatusCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public TodoStatus Status { get; set; }

    public void Execute()
    {
        if (!TodoList.IsValidIndex(Index))
        {
            Console.WriteLine("Неверный индекс задачи");
            return;
        }

        TodoList.SetStatus(Index, Status);
        FileManager.SaveTodos(TodoList, Program.TodoFilePath);
        Console.WriteLine($"Статус задачи {Index} изменён на {Status}");
    }
}
