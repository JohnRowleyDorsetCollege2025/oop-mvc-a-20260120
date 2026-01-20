using Microsoft.AspNetCore.Mvc;
using oop_mvc_a_20260120.Models;

namespace oop_mvc_a_20260120.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Submit(ContactFormModel data)
        {
            return View(data);
        }
    }
}
