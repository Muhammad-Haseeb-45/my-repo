using System.Diagnostics;
using System.Threading.Tasks;
using application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace application.Controllers
{
    public class HomeController : Controller
    {
        private readonly studentdbcontext db;

        public HomeController(studentdbcontext db)
        {
            this.db = db;
        }


        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("MyKey") != null)
            {
                return View();
            }
            return RedirectToAction("Login");            
        }
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Logout()
        {
            if (HttpContext.Session.GetString("MyKey") != null)
            {
                HttpContext.Session.Remove("MyKey");
                return RedirectToAction("Login");
            }
            return View();
        }
        [HttpPost]
        public IActionResult Login(userTBL user)
        {
            var User = db.Users.Where(x => x.Email == user.Email && x.Password == user.Password).FirstOrDefault();
            if(User != null)
            {
                HttpContext.Session.SetString("MyKey", user.Email);
                return RedirectToAction("Index");
            }
          
            
          
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Student(Student s)
        {
            if (HttpContext.Session.GetString("MyKey") != null)
            {
                var std = db.Students.ToList();

                return View(std);
            }
            return RedirectToAction("Login");

          
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student std)
        {
            if (ModelState.IsValid)
            {
                await db.Students.AddAsync(std);
                await db.SaveChangesAsync();
                TempData["insert success"] = "Data inserted .....";
                return RedirectToAction("Student");
            }
            else 
            {
                RedirectToAction("Error");
            }

            
            return View(std);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null|| db.Students ==null )
            {
                return NotFound();
            }
            var std = await db.Students.FirstOrDefaultAsync(x => x.id == id);
            return View(std);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id == null || db.Students == null)
            {
                return NotFound();
            }
            var std = await db.Students.FirstOrDefaultAsync(y => y.id == id);
            if(std==null)
            {
                return NotFound();
            }
            return View(std);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Student std)
        {
            if(id!= std.id)
            {
                return NotFound(std);
            }
            if (ModelState.IsValid)
            {
                db.Students.Update(std);
                await db.SaveChangesAsync();
                TempData["Edit success"] = "Update Successfully .....";
                return RedirectToAction("Student");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null || db.Students == null)
            {
                return NotFound();
            }
            var std = await db.Students.FirstOrDefaultAsync(y => y.id == id);
            if(std==null)
            {
                return NotFound();
            }
            return View(std);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Student std)
        {
            if (std == null || db.Students == null)
            {
                return NotFound();
            }
            db.Students.Remove(std);
            await db.SaveChangesAsync();
            TempData["Delete success"] = "Data Deleted successfully .....";
            return RedirectToAction("Student");
        }
        public IActionResult Privacy()
        {
            if (HttpContext.Session.GetString("MyKey") != null)
            {
                return View();
            }
            return RedirectToAction("Login");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
