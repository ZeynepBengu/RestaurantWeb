using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class ProductsController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        [HttpGet]
        public ActionResult Index()
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            return View(db.Products.OrderBy(p => p.ProductID).ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            return View(new Product { StockQuantity = 20, IsAvailable = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Product product, HttpPostedFileBase imageFile)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(product.ProductName) || product.Price <= 0)
            {
                ModelState.AddModelError("", "Product name and valid price are required.");
                return View(product);
            }

            if (imageFile != null && imageFile.ContentLength > 0)
            {
                string folder = Server.MapPath("~/Content/ProductImages");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                string fileName = Path.GetFileName(imageFile.FileName);
                string path = Path.Combine(folder, fileName);
                imageFile.SaveAs(path);
                product.ImagePath = "~/Content/ProductImages/" + fileName;
            }

            db.Products.Add(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product input, HttpPostedFileBase imageFile)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var product = db.Products.Find(input.ProductID);
            if (product == null) return HttpNotFound();

            if (string.IsNullOrWhiteSpace(input.ProductName) || input.Price <= 0)
            {
                ModelState.AddModelError("", "Product name and valid price are required.");
                return View(input);
            }

            product.ProductName = input.ProductName;
            product.Price = input.Price;
            product.Category = input.Category;
            product.Description = input.Description;
            product.Ingredients = input.Ingredients;
            product.WeightGrams = input.WeightGrams;
            product.StockQuantity = input.StockQuantity;
            product.IsAvailable = input.IsAvailable;

            if (imageFile != null && imageFile.ContentLength > 0)
            {
                string folder = Server.MapPath("~/Content/ProductImages");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                string fileName = Path.GetFileName(imageFile.FileName);
                string path = Path.Combine(folder, fileName);
                imageFile.SaveAs(path);
                product.ImagePath = "~/Content/ProductImages/" + fileName;
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            var product = db.Products.Find(id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}