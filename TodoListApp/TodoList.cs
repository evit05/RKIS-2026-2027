using System.Collections;

class TodoList : IEnumerable<TodoItem>
{
    private const int IndexWidth = 6;
    private const int TextWidth = 33;
    private const int StatusWidth = 14;
    private const int DateWidth = 16;
    private const string ColumnSeparator = " | ";

    private List<TodoItem> items = new List<TodoItem>();

    public int Count
    {
        get { return items.Count; }
    }

    public TodoItem this[int index]
    {
        get
        {
            CheckIndex(index);
            return items[index];
        }
    }

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        items.Add(item);
    }

    public void Delete(int index)
    {
        CheckIndex(index);
        items.RemoveAt(index);
    }

    public bool IsValidIndex(int index)
    {
        return index >= 0 && index < items.Count;
    }

    public void SetStatus(int index, TodoStatus status)
    {
        CheckIndex(index);
        items[index].SetStatus(status);
    }

    public IEnumerator<TodoItem> GetEnumerator()
    {
        for (int i = 0; i < items.Count; i++)
        {
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Список задач пуст");
            return;
        }

        string header = BuildRow("Индекс", "Задача", "Статус", "Обновлено",
            showIndex, showDone, showDate);
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        int index = 0;
        foreach (TodoItem item in this)
        {
            string row = BuildRow(index.ToString(), item.GetShortText(), item.GetStatusText(),
                item.GetDateText(), showIndex, showDone, showDate);
            Console.WriteLine(row);
            index++;
        }
    }

    private void CheckIndex(int index)
    {
        if (!IsValidIndex(index))
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    private static string BuildRow(string index, string text, string status, string date,
        bool showIndex, bool showStatus, bool showDate)
    {
        string row = "";

        if (showIndex)
        {
            row += index.PadRight(IndexWidth) + ColumnSeparator;
        }

        row += text.PadRight(TextWidth);

        if (showStatus)
        {
            row += ColumnSeparator + status.PadRight(StatusWidth);
        }

        if (showDate)
        {
            row += ColumnSeparator + date.PadRight(DateWidth);
        }

        return row;
    }
}
