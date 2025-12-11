using _2143PERANDOSCRUOPERATION3.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2143PERANDOSCRUOPERATION3.Controllers
{
    public class _2143PERANDOSDASHBOARDController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _2143PERANDOSDASHBOARDController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return RedirectToAction("Index", "_2143PERANDOSLOGIN");
            }

            ViewBag.TotalStudents = _context.Students.Count();
            ViewBag.TotalCourses = _context.Courses.Count();
            ViewBag.MaleCount = _context.Students.Count(s => s.GENDER == "Male");
            ViewBag.FemaleCount = _context.Students.Count(s => s.GENDER == "Female");

            return View();
        }
    }
}
