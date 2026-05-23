using Business;
using Microsoft.AspNetCore.Mvc;
using DataAccess;
using DataAccess.Models;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly TaskService _taskService;

        public HomeController()
        {
            var repository = new TaskRepository();
            _taskService = new TaskService(repository);
        }

        public IActionResult Index()
        {
            var tasks = _taskService.GetTasks();
            return View(tasks);
        }

        [HttpPost]
        public IActionResult AddTask(string title)
        {
            _taskService.AddTask(title);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            _taskService.CompleteTask(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteTask(int id)
        {
            _taskService.DeleteTask(id);
            return RedirectToAction("Index");
        }
    }
}