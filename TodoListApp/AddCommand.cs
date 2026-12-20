using System.Text;

class AddCommand : ICommand
{
    private const string Prompt = "> ";
    private const string MultilineEnd = "!end";

    public TodoList TodoList { get; set; } = null!;
    public string Text { get; set; } = "";
    public bool IsMultiline { get; set; }

    public void Execute()
    {
        string text = IsMultiline ? ReadMultilineText() : Text;
        if (text == "")
        {
            Console.WriteLine("Текст задачи не может быть пустым");
            return;
        }

        TodoList.Add(new TodoItem(text));
	FileManager.SaveTodos(TodoList, Program.TodoFilePath);
        Console.WriteLine("Задача добавлена");
    }

    private static string ReadMultilineText()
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

        return builder.ToString();
    }
}
