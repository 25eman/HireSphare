using Microsoft.AspNetCore.Mvc;

namespace Hiresphere.Controllers
{
    public class CompanylistController : Controller
    {
        public IActionResult Companylist()
        {
            return View();
        }
    }
}
