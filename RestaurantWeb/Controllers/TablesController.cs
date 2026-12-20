using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class TablesController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        [HttpGet]
        public ActionResult Index()
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            return View(db.RestaurantTables.OrderBy(t => t.TableNumber).ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            return View(new RestaurantTable { Capacity = 4, IsAvailable = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RestaurantTable table)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(table.TableNumber) || table.Capacity < 1)
            {
                ModelState.AddModelError("", "Table number and valid capacity (min 1) are required.");
                return View(table);
            }

            db.RestaurantTables.Add(table);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            var table = db.RestaurantTables.Find(id);
            if (table == null) return HttpNotFound();
            return View(table);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RestaurantTable input)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var table = db.RestaurantTables.Find(input.TableID);
            if (table == null) return HttpNotFound();

            if (string.IsNullOrWhiteSpace(input.TableNumber) || input.Capacity < 1)
            {
                ModelState.AddModelError("", "Table number and valid capacity are required.");
                return View(input);
            }

            table.TableNumber = input.TableNumber;
            table.Capacity = input.Capacity;
            table.Location = input.Location;
            table.IsAvailable = input.IsAvailable;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            var table = db.RestaurantTables.Find(id);
            if (table == null) return HttpNotFound();
            return View(table);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");
            var table = db.RestaurantTables.Find(id);
            if (table != null)
            {
                db.RestaurantTables.Remove(table);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}