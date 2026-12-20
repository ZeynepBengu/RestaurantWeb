using System;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class CustomerAccountController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        [HttpGet]
        public ActionResult SignUp()
        {
            return View(new Customer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignUp(Customer customer, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(customer.CustomerName) ||
                string.IsNullOrWhiteSpace(customer.Email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Name, Email and Password are required.");
                return View(customer);
            }

            // E-posta formati: MailAddress gecersiz adreste FormatException firlatir
            try
            {
                var parsed = new MailAddress(customer.Email.Trim());
                if (parsed.Address != customer.Email.Trim()) throw new FormatException();
            }
            catch (FormatException)
            {
                ModelState.AddModelError("", "Please enter a valid email address.");
                return View(customer);
            }

            if (password.Length < 6)
            {
                ModelState.AddModelError("", "Password must have at least 6 characters.");
                return View(customer);
            }

            if (password != confirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View(customer);
            }

            bool emailExists = db.Customers.Any(c => c.Email == customer.Email);
            if (emailExists)
            {
                ModelState.AddModelError("", "This email is already registered.");
                return View(customer);
            }

            customer.PasswordHash = HashPassword(password);
            db.Customers.Add(customer);
            db.SaveChanges();

            return RedirectToAction("SignIn");
        }

        [HttpGet]
        public ActionResult SignIn(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignIn(string email, string password, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Email and password are required.");
                return View();
            }

            string hash = HashPassword(password);
            var customer = db.Customers
                .FirstOrDefault(c => c.Email == email && c.PasswordHash == hash);

            if (customer == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View();
            }

            Session.Remove("AdminID");
            Session["CustomerID"] = customer.CustomerID;
            Session["CustomerName"] = customer.CustomerName;

            // Sadece site ici adrese yonlendir (disaridan gelen link ile baska siteye gidilmesin)
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Shop");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignOut()
        {
            Session.Clear();
            return RedirectToAction("Index", "Shop");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}