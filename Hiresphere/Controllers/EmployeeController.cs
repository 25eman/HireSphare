using System.Runtime.ConstrainedExecution;
using Hiresphere.Areas.Identity.Data;
using Hiresphere.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
namespace Hiresphere.Controllers


{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext employeecontext;
        IWebHostEnvironment env;
        public EmployeeController(ApplicationDbContext employeecontext, IWebHostEnvironment env)
        {
            this.employeecontext = employeecontext;
            this.env = env;
        }

       
       

        // GET: EmployeeController
        public ActionResult Index()
        {
            var data = employeecontext.Employee.ToList();

            return View(data);
        }



        // GET: EmployeeController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        public IActionResult Create(Employeewithimage emp)
        {
            if (ModelState.IsValid)
            {
                if (emp.Logo != null)
                {
                    string folder = Path.Combine(env.WebRootPath, "images");

                    string fileName = Guid.NewGuid().ToString() + "_" + emp.Logo.FileName;

                    string filePath = Path.Combine(folder, fileName);
                    emp.Logo.CopyTo(new FileStream(filePath, FileMode.Create));

                    Employee empdata = new Employee()
                    {

                        OwnerName = emp.OwnerName,
                        Website = emp.Website,    
                        CompanyName = emp.CompanyName,
                        Location = emp.Location,
                        Description = emp.Description,
                        Email = emp.Email,
                        Phone = emp.Phone,
                        Logo = "/images/" + fileName,
                        UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    };

                    employeecontext.Employee.Add(empdata);
                    employeecontext.SaveChanges();

                    return RedirectToAction("Index");

                }


        }

            return View(emp);
    }

        public IActionResult Delete(int id)
        {
            var data = employeecontext.Employee.Find(id);

            if (data == null)
            {
                return NotFound();
            }

            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirm(int id)
        {
            var data = employeecontext.Employee.Find(id);

            if (data != null)
            {

                employeecontext.Employee.Remove(data);
                employeecontext.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        //[HttpPost, ActionName("delete")]
        //public IActionResult deleteconfirm(int id)
        //{

        //    HttpResponseMessage response = Employee.Find.Result;
        //    if (response.IsSuccessStatusCode)
        //    {
        //        return RedirectToAction("index");
        //    }
        //    return View();
        //}
    }

}
