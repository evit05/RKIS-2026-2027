class TodoItem
{
    private const int ShortTextLength = 30;
    private const string DateFormat = "dd.MM.yyyy HH:mm";

    public string Text { get; private set; }
    public TodoStatus Status { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text) : this(text, TodoStatus.NotStarted, DateTime.Now)
    {
    }

    public TodoItem(string text, TodoStatus status, DateTime lastUpdate)
    {
        ArgumentNullException.ThrowIfNull(text);

        Text = text;
        Status = status;
        LastUpdate = lastUpdate;
    }

    public void SetStatus(TodoStatus status)
    {
        Status = status;
        LastUpdate = DateTime.Now;
    }

    public void UpdateText(string newText)
    {
        ArgumentNullException.ThrowIfNull(newText);

        Text = newText;
        LastUpdate = DateTime.Now;
    }

    public string GetShortText()
    {
        string singleLine = Text.Replace(' ', ' ');
        if (singleLine.Length > ShortTextLength)
        {
            return singleLine.Substring(0, ShortTextLength) + "...";
        }
        return singleLine;
    }

    public string GetStatusText()
    {
        return Status switch
        {
            TodoStatus.NotStarted => "Не начато",
            TodoStatus.InProgress => "В процессе",
            TodoStatus.Completed => "Выполнено",
            TodoStatus.Postponed => "Отложено",
            TodoStatus.Failed => "Провалено",
            _ => Status.ToString()
        };
    }

    public string GetDateText()
    {
        return LastUpdate.ToString(DateFormat);
    }

    public string GetShortInfo()
    {
        return $"{GetShortText()} | {GetStatusText()} | {GetDateText()}";
    }

    public string GetFullInfo()
    {
        return $"Текст: {Text}\nСтатус: {GetStatusText()}\nИзменена: {GetDateText()}";
    }
}
