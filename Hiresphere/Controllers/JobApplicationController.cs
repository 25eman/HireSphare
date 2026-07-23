using System.Security.Claims;
using Hiresphere.Areas.Identity.Data;
using Hiresphere.Migrations;
using Hiresphere.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
namespace Hiresphere.Controllers
{
    public class JobApplicationController : Controller
    {
        private readonly ApplicationDbContext context;
        private readonly IWebHostEnvironment env;

        public JobApplicationController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            this.context = context;
            this.env = env;
        }

        [Authorize]
        public IActionResult Apply(int id)
        {
            var data = context.Job.FirstOrDefault(j => j.Id == id);

            if (data == null)
            {
                return NotFound();
            }

            Jobwithimage model = new Jobwithimage()
            {
                JobId = data.Id,
               JobTitle =data.Title
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Apply(Jobwithimage job)
        {
            if (ModelState.IsValid)
            {
                if (job.CV != null)
                {
                    string folder = Path.Combine(env.WebRootPath, "Cv");

                    string fileName = Guid.NewGuid().ToString() + "_" + job.CV.FileName;

                    string filePath = Path.Combine(folder, fileName);
                    job.CV.CopyTo(new FileStream(filePath, FileMode.Create));

                    string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                    var jobSeeker = context.Jobseeker
                        .FirstOrDefault(x => x.UserId == userId);
                    if (jobSeeker == null)
                    {
                        return RedirectToAction("Create", "JobSeeker");
                    }
                    JobApplication application = new JobApplication()
                    {
                        JobId = job.JobId,                  // Hidden field se aayega
                        JobSeekerId = jobSeeker.Id,      // Logged-in user se niklega
                        AppliedDate = DateTime.Now,
                        Status = "Pending",
                        CoverLetter = "/Cv/" + fileName
                    };

                    context.JobApplication.Add(application);
                    context.SaveChanges();

                    return RedirectToAction("Index");

                }


            }

            return View(job);
        }

    }
}