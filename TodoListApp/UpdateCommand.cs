class UpdateCommand : ICommand
{
    public TodoList TodoList { get; set; } = null!;
    public int Index { get; set; }
    public string NewText { get; set; } = "";

    public void Execute()
    {
        if (!TodoList.IsValidIndex(Index))
        {
            Console.WriteLine("Неверный индекс задачи");
            return;
        }

        TodoList.GetItem(Index).UpdateText(NewText);
	FileManager.SaveTodos(TodoList, Program.TodoFilePath);
        Console.WriteLine("Задача обновлена");
    }
}
