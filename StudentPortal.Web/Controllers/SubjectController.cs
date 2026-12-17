using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Web.Data;
using StudentPortal.Web.Models;
using StudentPortal.Web.Models.Entities;

namespace StudentPortal.Web.Controllers
{
    public class SubjectController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public SubjectController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult AddSubject()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> AddSubject(AddSubjectViewModel viewModel)
        {
            var subject = new Subject
            {
                CourseCode = viewModel.CourseCode,
                SubjectName = viewModel.SubjectName,
                CreditHours = viewModel.CreditHours,
                Elective = viewModel.Elective
            };
            await dbContext.Subjects.AddAsync(subject);
            await dbContext.SaveChangesAsync();
            return View();
        }

        [HttpGet]

        public async Task<IActionResult> SubjectList()
        {
           var subjects = await dbContext.Subjects.ToListAsync();
                       return View(subjects);
        }
    }
}
