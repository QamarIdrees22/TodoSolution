using System.Collections.Generic;
using System.Linq;
using DataAccess;
using DataAccess.Models;

namespace Business
{
    public class TaskService
    {
        private readonly TaskRepository _repository;

        public TaskService(TaskRepository repository)
        {
            _repository = repository;
        }

        public List<TaskItem> GetTasks()
        {
            return _repository.GetAll();
        }

        public void AddTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return;
            var tasks = _repository.GetAll();
            int newId = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
            var newTask = new TaskItem { Id = newId, Title = title, IsComplete = false };
            _repository.Add(newTask);
        }

        public void CompleteTask(int id)
        {
            var task = _repository.GetById(id);
            if (task != null) task.IsComplete = true;
        }

        public void DeleteTask(int id)
        {
            _repository.Delete(id);
        }
    }
}