using System;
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
            }
            ValidatePhoto(imageFile);
            if (!ModelState.IsValid) return View(product);

            string uploaded = SavePhoto(imageFile);
            if (uploaded != null) product.ImagePath = uploaded;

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
            }
            ValidatePhoto(imageFile);
            if (!ModelState.IsValid) return View(input);

            product.ProductName = input.ProductName;
            product.Price = input.Price;
            product.Category = input.Category;
            product.Description = input.Description;
            product.Ingredients = input.Ingredients;
            product.WeightGrams = input.WeightGrams;
            product.StockQuantity = input.StockQuantity;
            product.IsAvailable = input.IsAvailable;

            string uploaded = SavePhoto(imageFile);
            if (uploaded != null) product.ImagePath = uploaded;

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
            if (product == null) return HttpNotFound();

            // Siparisi olan urun silinemez (FK_ProductOrder hata verir).
            // Bunun yerine Edit ile "Available" kapatilarak menuden kaldirilir.
            if (db.Orders.Any(o => o.ProductID == id))
            {
                TempData["ProductWarning"] = product.ProductName +
                    " belongs to existing orders and cannot be deleted. Use Edit and untick Available to hide it from the menu.";
                return RedirectToAction("Index");
            }

            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Sadece JPG/PNG ve en fazla 2 MB kabul edilir
        private void ValidatePhoto(HttpPostedFileBase photo)
        {
            if (photo == null || photo.ContentLength == 0) return;
            string ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
            if ((ext != ".jpg" && ext != ".jpeg" && ext != ".png") || photo.ContentLength > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("", "Only JPG or PNG images under 2 MB are allowed.");
            }
        }

        // Kullanicinin gonderdigi dosya adi yerine GUID ile yeni bir ad uretilir
        // (ayni isimli dosyanin ustune yazilmasini ve tehlikeli dosya adlarini onler)
        private string SavePhoto(HttpPostedFileBase photo)
        {
            if (photo == null || photo.ContentLength == 0) return null;
            string ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
            string fileName = Guid.NewGuid().ToString("N") + ext;
            string folder = Server.MapPath("~/Content/ProductImages");
            Directory.CreateDirectory(folder);
            photo.SaveAs(Path.Combine(folder, fileName));
            return "~/Content/ProductImages/" + fileName;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
