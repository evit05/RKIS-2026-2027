class TodoItem
{
    private const int ShortTextLength = 30;
    private const string DoneText = "Выполнена";
    private const string NotDoneText = "Не выполнена";
    private const string DateFormat = "dd.MM.yyyy HH:mm";

    public string Text { get; private set; }
    public bool IsDone { get; private set; }
    public DateTime LastUpdate { get; private set; }

    public TodoItem(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        Text = text;
        IsDone = false;
        LastUpdate = DateTime.Now;
    }

    public TodoItem(string text, bool isDone, DateTime lastUpdate)
    {
        ArgumentNullException.ThrowIfNull(text);

        Text = text;
        IsDone = isDone;
        LastUpdate = lastUpdate;
    }

    public void MarkDone()
    {
        IsDone = true;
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
        return IsDone ? DoneText : NotDoneText;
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
        return $"Текст: {Text}, Статус: {GetStatusText()}, Изменена: {GetDateText()}";
    }
}
