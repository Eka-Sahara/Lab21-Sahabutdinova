Console.Write("Сколько задач добавить сначала: ");
int count = Convert.ToInt32(Console.ReadLine());

List<string> tasks = new List<string>();

for (int i = 0; i < count; i++)
{
    Console.Write($"Задача {i + 1}: ");
    string title = Console.ReadLine() ?? "";
    tasks.Add(title);
}

System.Console.WriteLine();
PrintTasks(tasks);

Console.Write("\nНовая задача: ");
tasks.Add(Console.ReadLine() ?? "");

System.Console.WriteLine("Задача добавлена.");

Console.Write("\nНовая задача по индексу: ");
string newTask = Console.ReadLine() ?? "";

Console.Write("Индекс вставки: ");
int index = int.Parse(Console.ReadLine());

bool canInsertTask = InsertTaskSafe(tasks, index, newTask);

if (canInsertTask)
{
    System.Console.WriteLine("Задача вставлена.");
}
else
{
    System.Console.WriteLine("Недопустимый индекс вставки.");
}

Console.Write("\nНазвание задачи для удаления: ");
string taskToRemove = Console.ReadLine() ?? "";

bool canRemoveTask = tasks.Remove(taskToRemove);

if (canRemoveTask)
{
    System.Console.WriteLine("Первое совпадение удалено.");
}
else
{
    System.Console.WriteLine("Задача не найдена.");
}

Console.Write("\nИндекс задачи для удаления: ");
int indexToRemove = int.Parse(Console.ReadLine());

bool canRemoveByIndex = RemoveTaskAtSafe(tasks, indexToRemove);

if (canRemoveByIndex)
{
    System.Console.WriteLine("Задача по индексу удалена.");
} else
{
    System.Console.WriteLine("Недопустимый индекс.");
}

Console.Write("\nНазвание задачи для поиска: ");
string taskToSearch = Console.ReadLine() ?? "";

int searchedIndex = tasks.IndexOf(taskToSearch);

if (searchedIndex != -1)
{
    System.Console.WriteLine($"Индекс задачи: {searchedIndex}");
}
else
{
    System.Console.WriteLine("Задача не найдена.");
}

System.Console.WriteLine("\n>>> Итоговый список дел <<<");
System.Console.WriteLine($"\nКоличество задач: {tasks.Count}");
PrintTasks(tasks);

void PrintTasks(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список пуст");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i}: {tasks[i]}");
    }
}

bool InsertTaskSafe(List<string> tasks, int index, string title)
{
    if (index < 0 || index > tasks.Count)
    {
        return false;
    }

    tasks.Insert(index, title);
    return true;
}

bool RemoveTaskAtSafe(List<string> tasks, int index)
{
    if (index < 0 || index >= tasks.Count)
    {
        return false;
    }

    tasks.RemoveAt(index);
    return true;
}
