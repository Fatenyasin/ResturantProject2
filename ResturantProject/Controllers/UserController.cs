using Microsoft.AspNetCore.Mvc;
using ResturantProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ResturantProject.Controllers
{
    public class UserController : Controller
    {
        private UserContext context { get; set; }
        public UserController(UserContext ctx) => context = ctx;
        public IActionResult Index()
        {
            var users = (context.User as DbSet<User>).Include(u => u.Reservations).ToList();
            return View(users);
        }
        public IActionResult Search(string searchkey)
        {
            var User = context.User.Include(s => s.Reservations).Where(s => s.Createdat.Equals(searchkey)).ToList();
            return View("Index", User);
        }

        public UserContext GetContext()
        {
            return context;
        }

        public IActionResult Delete(int id, UserContext userContext) {
            User user = context.User.Find(id);
            if (user != null)
            {
                userContext.User.Remove(user);
                userContext.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            ViewBag.Reservations = context.Reservations.OrderBy(g => g.ReservationId).ToList();
            return View("Edit", new User());
        }

        [HttpPost]
        public IActionResult Add(User s)
        {
            context.User.Add(s);
            context.SaveChanges();
            return RedirectToAction("Index", "User");

        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            ViewBag.Reservations = context.Reservations.OrderBy(g => g.ReservationId).ToList();
            var User = context.User.Find(id);
            return View(User);
        }

        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                if (user.UserId == 0)
                    context.User.Add(user);
                else
                    context.User.Update(user);
                context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Action = (user.UserId == 0) ? "Add" : "Edit";
                ViewBag.Reservations = context.Reservations.OrderBy(g => g.ReservationId).ToList();
                return View(user);
            }
        }


        [HttpGet]
        public IActionResult login()
        {
            if (HttpContext.Session.GetInt32("userId") == null)
                return View();
            return View("welcom");
        }
        [HttpPost]
        public IActionResult login(int usId, string usPass)
        {
            User u = context.User.Where(u => u.UserId == usId && u.Password == usPass).FirstOrDefault();
            if (u != null)
            {
                HttpContext.Session.SetInt32("usId", u.UserId);
                return View("welcom", u.UserName);
            }
            else
            { return View("login"); }
        }
        public IActionResult SDetails()
        {
            if (HttpContext.Session.GetInt32("usId") == null)
            {
                return RedirectToAction("login");
            }
            else
            {
                int? userId = HttpContext.Session.GetInt32("usId");
                User u = context.User.Find(userId);
                return View(u);

            }

        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetInt32("usId") == null)
                return RedirectToAction("login");

            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string newPass)
        {
            int? uid = HttpContext.Session.GetInt32("usId");
            User u = context.User.Find(uid);
            u.Password = newPass;

            context.Users.Update(u);
            context.SaveChanges();

            return RedirectToAction("SDetails");

        }


        public IActionResult logout()
        {
            HttpContext.Session.Clear();
            return View("login");
        }


    }
}



