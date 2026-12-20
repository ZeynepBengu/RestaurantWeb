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

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}