using _2143PERANDOSCRUOPERATION3.Data;
using _2143PERANDOSCRUOPERATION3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2143PERANDOSCRUOPERATION3.Controllers
{
    public class _2143PERANDOSCOURSECONTROLLERController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _2143PERANDOSCOURSECONTROLLERController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool CheckSession()
        {
            return HttpContext.Session.GetString("UserName") != null;
        }

        // GET: Courses
        public async Task<IActionResult> Index()
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            var courses = await _context.Courses.ToListAsync();
            return View(courses);
        }

        // GET: Courses/Create
        public IActionResult Create()
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");
            return View();
        }

        // POST: Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(_2143PERANDOSCOURSE course)
        {
            if (ModelState.IsValid)
            {
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            if (id == null) return NotFound();

            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            return View(course);
        }

        // POST: Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, _2143PERANDOSCOURSE course)
        {
            if (id != course.COURSEID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(course.COURSEID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            if (id == null) return NotFound();

            var course = await _context.Courses.FirstOrDefaultAsync(m => m.COURSEID == id);
            if (course == null) return NotFound();

            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.COURSEID == id);
        }
    }
}
