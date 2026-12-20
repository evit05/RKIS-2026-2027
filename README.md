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
