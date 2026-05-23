using System.Collections.Generic;
using System.Linq;
using DataAccess.Models;

namespace DataAccess
{
    public class TaskRepository
    {
        private static List<TaskItem> tasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "تدرب على MVC", IsComplete = false },
            new TaskItem { Id = 2, Title = "تدرب على N-tier", IsComplete = false },
            new TaskItem { Id = 3, Title = "تدرب على Git", IsComplete = false }
        };

        public List<TaskItem> GetAll() => tasks;

        public void Add(TaskItem task) => tasks.Add(task);

        public TaskItem GetById(int id) => tasks.FirstOrDefault(t => t.Id == id);

        public void Delete(int id)
        {
            var task = GetById(id);
            if (task != null)
                tasks.Remove(task);
        }
    }
}