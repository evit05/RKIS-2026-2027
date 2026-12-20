class TodoList
{
    private const int InitialCapacity = 2;
    private const int ExpandFactor = 2;
    private const int IndexWidth = 6;
    private const int TextWidth = 33;
    private const int StatusWidth = 14;
    private const int DateWidth = 16;
    private const string ColumnSeparator = " | ";

    private TodoItem[] items = new TodoItem[InitialCapacity];
    private int count;

    public int Count
    {
        get { return count; }
    }

    public void Add(TodoItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (count == items.Length)
        {
            IncreaseArray(items, item);
        }
        else
        {
            items[count] = item;
        }

        count++;
    }

    public void Delete(int index)
    {
        CheckIndex(index);

        for (int i = index; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        count--;
        items[count] = null!;
    }

    public TodoItem GetItem(int index)
    {
        CheckIndex(index);
        return items[index];
    }

    public bool IsValidIndex(int index)
    {
        return index >= 0 && index < count;
    }

    public void View(bool showIndex, bool showDone, bool showDate)
    {
        if (count == 0)
        {
            Console.WriteLine("Список задач пуст");
            return;
        }

        string header = BuildRow("Индекс", "Задача", "Статус", "Обновлено",
            showIndex, showDone, showDate);
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        for (int i = 0; i < count; i++)
        {
            TodoItem item = items[i];
            string row = BuildRow(i.ToString(), item.GetShortText(), item.GetStatusText(),
                item.GetDateText(), showIndex, showDone, showDate);
            Console.WriteLine(row);
        }
    }

    private void IncreaseArray(TodoItem[] oldItems, TodoItem item)
    {
        TodoItem[] newItems = new TodoItem[oldItems.Length * ExpandFactor];
        for (int i = 0; i < count; i++)
        {
            newItems[i] = oldItems[i];
        }

        newItems[count] = item;
        items = newItems;
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= count)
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
