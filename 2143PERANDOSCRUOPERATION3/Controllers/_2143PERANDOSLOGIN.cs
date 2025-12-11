using System.Linq;
using _2143PERANDOSCRUOPERATION3.Data;
using Microsoft.AspNetCore.Mvc;

namespace _2143PERANDOSCRUOPERATION3.Controllers
{
    public class _2143PERANDOSLOGINController : Controller
    {
        private readonly ApplicationDbContext _context;

        public _2143PERANDOSLOGINController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(string fname, string lname, string password)
        {
            var f = (fname ?? string.Empty).Trim().ToLowerInvariant();
            var l = (lname ?? string.Empty).Trim().ToLowerInvariant();
            var p = (password ?? string.Empty).Trim();

            var user = _context.Users.FirstOrDefault(u => u.FNAME.ToLower() == f && u.LNAME.ToLower() == l && u.PASSWORD == p);

            if (user != null)
            {
                HttpContext.Session.SetString("UserName", $"{user.FNAME} {user.LNAME}");
                HttpContext.Session.SetInt32("UserId", user.USERID);
                return RedirectToAction("Index", "_2143PERANDOSDASHBOARD");
            }

            ViewBag.Error = "Invalid credentials!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
