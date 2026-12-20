using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class AccountController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        [HttpGet]
        public ActionResult Login()
        {
            return View(new Admin());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(Admin model)
        {
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError("", "Username and password are required.");
                return View(model);
            }

            var admin = db.Admins
                .Where(a => a.Username == model.Username && a.Password == model.Password)
                .FirstOrDefault();

            if (admin == null)
            {
                ModelState.AddModelError("", "Invalid admin credentials.");
                return View(model);
            }

            Session.Remove("CustomerID");
            Session["AdminID"] = admin.AdminID;
            Session["AdminUsername"] = admin.Username;

            return RedirectToAction("Dashboard", "Orders");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}