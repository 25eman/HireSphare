using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hiresphere.Controllers
{
    public class JobseekerController : Controller
    {
        // GET: JobseekerController
        public ActionResult Index()
        {
            return View();
        }

        // GET: JobseekerController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: JobseekerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: JobseekerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: JobseekerController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: JobseekerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: JobseekerController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: JobseekerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
