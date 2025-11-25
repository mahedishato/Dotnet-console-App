using MyApp.Services;
using MyApp.Data;

var taskService = new TaskService();
var taskStorage = new TaskStorage();

var loadedTasks = taskStorage.Load();
foreach (var task in loadedTasks)
{
    taskService.Addtask(task.Title ?? "Untitled Task");
}

while (true)
{
    Console.WriteLine("\nTask Manager");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View All Tasks");
    Console.WriteLine("3. Delete Task");
    Console.WriteLine("4. Exit");
    Console.Write("Choose an option: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter task title: ");
            var title = Console.ReadLine() ?? "Untitled Task";
            taskService.Addtask(title);
            taskStorage.save(taskService.GetAllTasks());
            Console.WriteLine("Task added.");
            break;
        case "2":
            var tasks = taskService.GetAllTasks();
            Console.WriteLine("\nAll Tasks:");
            foreach (var task in tasks)
            {
                Console.WriteLine($"ID: {task.Id}, Title: {task.Title}, Completed: {task.IsCompleted}");
            }
            break;
        case "3":
            Console.Write("Enter task ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                if (taskService.DeleteTask(id))
                {
                    taskStorage.save(taskService.GetAllTasks());
                    Console.WriteLine("Task deleted.");
                }
                else
                {
                    Console.WriteLine("Task not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID.");
            }
            break;
        case "4":
            return;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}