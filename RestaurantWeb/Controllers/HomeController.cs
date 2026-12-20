using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class HomeController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        public ActionResult Index()
        {
            var featuredProducts = db.Products
                .Where(p => p.IsAvailable)
                .OrderBy(p => p.ProductID)
                .Take(3)
                .ToList();

            ViewBag.AvailableTables = db.RestaurantTables.Count(t => t.IsAvailable);
            return View(featuredProducts);
        }

        // HAKKIMIZDA: giris gerektirmez (Session kontrolu yok), herkes gorebilir
        public ActionResult About()
        {
            // Sayilar sabit yazilmadi, veritabanindan cekiliyor
            // MSSQL: SELECT COUNT(*) FROM Products WHERE IsAvailable = 1
            ViewBag.DishCount = db.Products.Count(p => p.IsAvailable);
            // MSSQL: SELECT DISTINCT Category FROM Products WHERE IsAvailable = 1
            ViewBag.Categories = db.Products
                .Where(p => p.IsAvailable && p.Category != null)
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            // MSSQL: SELECT COUNT(*) FROM RestaurantTables
            ViewBag.TableCount = db.RestaurantTables.Count();
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}