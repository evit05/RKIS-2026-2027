Сделано консольное приложение, запрос имени, фамилии, и года рождения, вывод возраста
список команд:
add(добадение)
profile(профиль)
help(список команд)
view(показ задач)
exit(выход)
массив задач расширяется автоматически



done(завершение задачи)
delete(удаление задачи)
update(обновление задачи)



--multiline(возиожность писать больше строк в добавлении задачи)
read(чтение задач)



теперь объектно-ориентированная: классы TodoItem, TodoList, Profile в отдельных файлах, команда profile выводит данные через Profile.GetInfo()



Ввод пользователя обрабатывается через интерфейс ICommand.
Для каждой команды создан отдельный класс (AddCommand, ViewCommand,
ReadCommand, DoneCommand, DeleteCommand, UpdateCommand, ProfileCommand,
HelpCommand, ExitCommand, ErrorCommand).
Статический класс CommandParser разбирает строку, создаёт нужную команду
и передаёт ей TodoList или Profile.
Main читает строку, вызывает CommandParser.Parse() и выполняет Execute().

Данные сохраняются в папке data рядом с программой:
- profile.txt - имя, фамилия и год рождения;
- todo.csv - задачи в формате Index;Text;IsDone;LastUpdate.

Класс FileManager содержит методы EnsureDataDirectory, SaveProfile,
LoadProfile, SaveTodos и LoadTodos. При запуске данные загружаются, если
файлов нет - создаются новые. После add, done, update, delete задачи
автоматически сохраняются. Текст с ; и переносами строк экранируется.



- TodoList хранит задачи в List, поддерживает индексатор и перебор через foreach (yield return).
- Булево IsDone заменено на enum TodoStatus: NotStarted, InProgress, Completed, Postponed, Failed.
- Новая команда: status <индекс> <статус>, например status 2 inprogress.
- Команда done удалена, view показывает статус текстом.
- В todo.csv статус сохраняется как имя значения enum.
