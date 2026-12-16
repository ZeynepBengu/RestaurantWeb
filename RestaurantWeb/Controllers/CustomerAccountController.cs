using System;
using System.Linq;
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
        public ActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignIn(string email, string password)
        {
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

            return RedirectToAction("Index", "Shop");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SignOut()
        {
            Session.Clear();
            return RedirectToAction("Index", "Shop");
        }
    }
}