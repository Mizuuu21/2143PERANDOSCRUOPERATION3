using _2143PERANDOSCRUOPERATION3.Data;
using _2143PERANDOSCRUOPERATION3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2143PERANDOSCRUOPERATION3.Controllers
{
    public class _2143PERANDOSREPORTSController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _2143PERANDOSREPORTSController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool CheckSession()
        {
            return HttpContext.Session.GetString("UserName") != null;
        }

        // All Students
        public async Task<IActionResult> AllStudents()
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            var students = await _context.Students.Include(s => s.Course).ToListAsync();

            // Prepare statistics for charts
            var courseStats = await _context.Students
                .Include(s => s.Course)
                .GroupBy(s => s.Course!.DESCRIPTION)
                .Select(g => new { Course = g.Key, Count = g.Count() })
                .ToListAsync();

            var totalStudents = courseStats.Sum(c => c.Count);
            ViewBag.CourseLabels = courseStats.Select(c => c.Course).ToArray();
            ViewBag.CourseData = courseStats.Select(c => totalStudents > 0 ? (c.Count * 100.0 / totalStudents) : 0).ToArray();

            var maleCount = await _context.Students.CountAsync(s => s.GENDER == "Male");
            var femaleCount = await _context.Students.CountAsync(s => s.GENDER == "Female");
            var total = maleCount + femaleCount;
            ViewBag.MalePercentage = total > 0 ? (maleCount * 100.0 / total) : 0;
            ViewBag.FemalePercentage = total > 0 ? (femaleCount * 100.0 / total) : 0;

            return View(students);
        }

        // Students Per Course
        public async Task<IActionResult> StudentPerCourse(int? courseId)
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            ViewBag.Courses = await _context.Courses.ToListAsync();

            if (courseId.HasValue)
            {
                var students = await _context.Students
                    .Include(s => s.Course)
                    .Where(s => s.COURSEID == courseId.Value)
                    .ToListAsync();
                return View(students);
            }

            return View(new List<_2143PERANDOSSTUDENT>());
        }

        // Birthday Celebrants Per Month
        public async Task<IActionResult> BirthdayCelebrants(int? month)
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            if (month.HasValue)
            {
                var students = await _context.Students
                    .Include(s => s.Course)
                    .Where(s => s.BDAY.Month == month.Value)
                    .ToListAsync();
                ViewBag.SelectedMonth = month.Value;
                return View(students);
            }

            return View(new List<_2143PERANDOSSTUDENT>());
        }

        // Percentage Per Course (Chart)
        public async Task<IActionResult> PercentagePerCourse()
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            var courseStats = await _context.Students
                .Include(s => s.Course)
                .GroupBy(s => s.Course!.DESCRIPTION)
                .Select(g => new { Course = g.Key, Count = g.Count() })
                .ToListAsync();

            var totalStudents = courseStats.Sum(c => c.Count);

            ViewBag.CourseLabels = courseStats.Select(c => c.Course).ToArray();
            ViewBag.CourseData = courseStats.Select(c => totalStudents > 0 ? (c.Count * 100.0 / totalStudents) : 0).ToArray();

            return View();
        }

        // Gender Percentage (Chart)
        public async Task<IActionResult> GenderPercentage()
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            var maleCount = await _context.Students.CountAsync(s => s.GENDER == "Male");
            var femaleCount = await _context.Students.CountAsync(s => s.GENDER == "Female");
            var total = maleCount + femaleCount;

            ViewBag.MalePercentage = total > 0 ? (maleCount * 100.0 / total) : 0;
            ViewBag.FemalePercentage = total > 0 ? (femaleCount * 100.0 / total) : 0;

            return View();
        }
    }
}
