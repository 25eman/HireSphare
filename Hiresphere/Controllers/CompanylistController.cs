using Hiresphere.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace Hiresphere.Controllers
{
    public class CompanylistController : Controller
    {
        private readonly ApplicationDbContext employeecontext;
        public CompanylistController(ApplicationDbContext employeecontext)
        {
            this.employeecontext = employeecontext;
           
        }
        public ActionResult Index()
        {
            var data = employeecontext.Employee.ToList();

            return View(data);
        }
    }
}
