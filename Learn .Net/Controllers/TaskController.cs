using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Learn_.Net.Controllers
{
    public class TaskController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            var model = new Learn_.Net.Models.Task
            {
                DueDate = DateTime.Now.AddDays(1),
                Categories = new List<SelectListItem>()
            }; 
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            ViewBag.Id = id;
            return View();
        }
    }
}
