using _2143PERANDOSCRUOPERATION3.Data;
using _2143PERANDOSCRUOPERATION3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2143PERANDOSCRUOPERATION3.Controllers
{
    public class _2143PERANDOSSTUDENTCONTROLLERController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _2143PERANDOSSTUDENTCONTROLLERController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool CheckSession()
        {
            return HttpContext.Session.GetString("UserName") != null;
        }

        // GET: Students
        public async Task<IActionResult> Index(string searchTerm, int? courseId)
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            var query = _context.Students.Include(s => s.Course).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var t = searchTerm.Trim().ToLowerInvariant();
                query = query.Where(s => s.FNAME.ToLower().Contains(t) || s.LNAME.ToLower().Contains(t));
            }

            if (courseId.HasValue)
            {
                query = query.Where(s => s.COURSEID == courseId.Value);
            }

            var students = await query.ToListAsync();

            ViewBag.Courses = new SelectList(_context.Courses, "COURSEID", "DESCRIPTION", courseId);
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedCourse = courseId;

            return View(students);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            ViewBag.Courses = new SelectList(_context.Courses, "COURSEID", "DESCRIPTION");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(_2143PERANDOSSTUDENT student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Courses = new SelectList(_context.Courses, "COURSEID", "DESCRIPTION");
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            ViewBag.Courses = new SelectList(_context.Courses, "COURSEID", "DESCRIPTION", student.COURSEID);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, _2143PERANDOSSTUDENT student)
        {
            if (id != student.STUDENTID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(student);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.STUDENTID))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Courses = new SelectList(_context.Courses, "COURSEID", "DESCRIPTION", student.COURSEID);
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (!CheckSession()) return RedirectToAction("Index", "_2143PERANDOSLOGIN");

            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.Course)
                .FirstOrDefaultAsync(m => m.STUDENTID == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.STUDENTID == id);
        }
    }
}
