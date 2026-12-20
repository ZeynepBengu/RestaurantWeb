using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class ShopController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        [HttpGet]
        public ActionResult Index(string search, string category, string sort)
        {
            var products = db.Products.Where(p => p.IsAvailable);

            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.ProductName.Contains(search));
            }

            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category == category);
            }

            if (sort == "price_asc")
            {
                products = products.OrderBy(p => p.Price);
            }
            else if (sort == "price_desc")
            {
                products = products.OrderByDescending(p => p.Price);
            }
            else
            {
                products = products.OrderBy(p => p.ProductName);
            }

            ViewBag.Categories = db.Products
                .Where(p => p.Category != null && p.Category != "")
                .Select(p => p.Category)
                .Distinct()
                .ToList();

            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.Sort = sort;

            return View(products.ToList());
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var product = db.Products.Find(id);
            if (product == null || !product.IsAvailable)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}