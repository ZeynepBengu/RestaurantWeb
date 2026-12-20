using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;
using RestaurantWeb.ViewModels;

namespace RestaurantWeb.Controllers
{
    public class OrdersController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        // ADMIN DASHBOARD (Hafta 12)
        [HttpGet]
        public ActionResult Dashboard()
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var vm = new OrderStatsViewModel
            {
                TotalOrders = db.Orders.Count(),
                PendingOrders = db.Orders.Count(o => o.Status == "Pending"),
                PreparingOrders = db.Orders.Count(o => o.Status == "Preparing"),
                CompletedOrders = db.Orders.Count(o => o.Status == "Completed"),
                CancelledOrders = db.Orders.Count(o => o.Status == "Cancelled"),
                TotalReservations = db.Reservations.Count(),
                PendingReservations = db.Reservations.Count(r => r.Status == "Pending")
            };

            return View(vm);
        }

        // ADMIN SIPARIS LISTESI (ViewModel ile - Hafta 12)
        [HttpGet]
        public ActionResult Index()
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var rows = db.Orders
                .OrderByDescending(o => o.OrderID)
                .Select(o => new OrderViewModel
                {
                    OrderID = o.OrderID,
                    CustomerName = o.Customer.CustomerName,
                    ProductName = o.Product.ProductName,
                    Quantity = o.Quantity,
                    Total = o.Quantity * o.Product.Price,
                    Address = o.Address,
                    IsGift = o.IsGift,
                    Status = o.Status
                })
                .ToList();

            return View(rows);
        }

        // SIPARIS DURUMU GUNCELLEME (Hafta 12)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int orderId, string status)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            // Sadece bu 4 durum kabul edilir; formdan baska bir deger gelirse 400 Bad Request
            var allowed = new[] { "Pending", "Preparing", "Completed", "Cancelled" };
            if (!allowed.Contains(status)) return new HttpStatusCodeResult(400);

            var order = db.Orders.Find(orderId);
            if (order == null) return HttpNotFound();

            order.Status = status;
            db.SaveChanges();
            TempData["StatusNotice"] = "Order #" + orderId + " updated to " + status + ".";

            return RedirectToAction("Index");
        }

        // ADMIN YENI SIPARIS EKLEME (Hafta 10 CRUD)
        [HttpGet]
        public ActionResult Create()
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            ViewBag.Customers = new SelectList(db.Customers.ToList(), "CustomerID", "CustomerName");
            ViewBag.Products = new SelectList(db.Products.ToList(), "ProductID", "ProductName");

            return View(new Order { Quantity = 1, Status = "Pending" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order input)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            if (input.Quantity < 1)
                ModelState.AddModelError("Quantity", "Quantity must be at least 1.");

            if (string.IsNullOrWhiteSpace(input.Status))
                input.Status = "Pending";

            if (!ModelState.IsValid)
            {
                ViewBag.Customers = new SelectList(db.Customers.ToList(), "CustomerID", "CustomerName", input.CustomerID);
                ViewBag.Products = new SelectList(db.Products.ToList(), "ProductID", "ProductName", input.ProductID);
                return View(input);
            }

            db.Orders.Add(input);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ADMIN SIPARIS DUZENLEME (Hafta 10 CRUD)
        [HttpGet]
        public ActionResult Edit(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var order = db.Orders.Find(id);
            if (order == null) return HttpNotFound();

            ViewBag.Products = new SelectList(db.Products.ToList(), "ProductID", "ProductName", order.ProductID);
            var customer = db.Customers.Find(order.CustomerID);
            ViewBag.CustomerName = customer != null ? customer.CustomerName : "";

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Order input)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var order = db.Orders.Find(input.OrderID);
            if (order == null) return HttpNotFound();

            order.ProductID = input.ProductID;
            order.Quantity = input.Quantity;
            order.Address = input.Address;
            order.IsGift = input.IsGift;
            order.Status = input.Status;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // ADMIN SIPARIS SILME (Hafta 10 CRUD)
        [HttpGet]
        public ActionResult Delete(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var order = db.Orders.Find(id);
            if (order == null) return HttpNotFound();

            var customer = db.Customers.Find(order.CustomerID);
            var product = db.Products.Find(order.ProductID);
            ViewBag.CustomerName = customer != null ? customer.CustomerName : "";
            ViewBag.ProductName = product != null ? product.ProductName : "";

            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["AdminID"] == null) return RedirectToAction("Login", "Account");

            var order = db.Orders.Find(id);
            if (order != null)
            {
                db.Orders.Remove(order);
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