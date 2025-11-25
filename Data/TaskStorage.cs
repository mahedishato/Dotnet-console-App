using System.Text.Json;
using MyApp.Models;

namespace MyApp.Data;

public class TaskStorage{
    private string filePath = "tasks.json";
    public void save(List<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }
    public List<TaskItem> Load()
    {
        if (!File.Exists(filePath))
        {
            return new List<TaskItem>();
        }
        var json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

} 