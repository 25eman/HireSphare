using Microsoft.AspNetCore.Mvc;

namespace Hiresphere.Controllers
{
    public class JobController : Controller
    {
        public IActionResult Job()
        {
            return View();
        }
    }
}
