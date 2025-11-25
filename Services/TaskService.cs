using MyApp.Models;

namespace MyApp.Services
{
    public class TaskService
    {
        private List<TaskItem> tasks = new();
        public void Addtask(string title)
        {
            var newTask = new TaskItem
            {
                Id = tasks.Count + 1,
                Title = title,
            };
            tasks.Add(newTask);
        }
        public List<TaskItem> GetAllTasks()
        {
            return tasks;
        }
        public bool DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                return true;
            }
            return false;
        }
        
    }
    
}
