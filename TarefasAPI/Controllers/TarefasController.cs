using Microsoft.AspNetCore.Mvc;

namespace TarefasAPI.Controllers
{
    public class TarefasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
