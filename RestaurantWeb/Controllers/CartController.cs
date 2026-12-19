using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class CartController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        [HttpGet]
        public ActionResult Index()
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            var ids = Session["Cart"] as List<int> ?? new List<int>();
            ViewBag.Quantities = ids
                .GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            var products = db.Products.Where(p => ids.Contains(p.ProductID)).ToList();
            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int productId, int quantity = 1)
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            if (quantity < 1) quantity = 1;

            // Urun gercekten var mi ve satista mi?
            var product = db.Products.Find(productId);
            if (product == null || !product.IsAvailable)
            {
                TempData["CartError"] = "This dish is not available right now.";
                return RedirectToAction("Index");
            }

            // Sepetteki adet + yeni adet stoktan fazla olamaz
            var cart = Session["Cart"] as List<int> ?? new List<int>();
            int inCart = cart.Count(id => id == productId);
            if (inCart + quantity > product.StockQuantity)
            {
                TempData["CartError"] = "Only " + product.StockQuantity + " portion(s) of " + product.ProductName +
                                        " left in stock. You already have " + inCart + " in your cart.";
                return RedirectToAction("Index");
            }

            for (int i = 0; i < quantity; i++)
            {
                cart.Add(productId);
            }
            Session["Cart"] = cart;

            return RedirectToAction("Index");
        }

        // Sepetten sadece 1 adet cikarir (Remove ise urunun hepsini cikarir)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Decrease(int productId)
        {
            var cart = Session["Cart"] as List<int>;
            if (cart != null)
            {
                cart.Remove(productId); // List.Remove ilk eslesen tek elemani siler
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int productId)
        {
            var cart = Session["Cart"] as List<int>;
            if (cart != null)
            {
                cart.RemoveAll(id => id == productId);
                Session["Cart"] = cart;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Checkout()
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            var ids = Session["Cart"] as List<int> ?? new List<int>();
            if (!ids.Any())
            {
                return RedirectToAction("Index");
            }

            var products = db.Products.Where(p => ids.Contains(p.ProductID)).ToList();
            ViewBag.Quantities = ids.GroupBy(id => id).ToDictionary(g => g.Key, g => g.Count());
            ViewBag.Total = products.Sum(p => p.Price * ids.Count(id => id == p.ProductID));

            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(string address, bool isGift = false)
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            var cart = Session["Cart"] as List<int>;
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                ModelState.AddModelError("", "Please enter a delivery address or table note.");
                return Checkout();
            }

            int customerId = (int)Session["CustomerID"];

            // 1) Once tum urunlerin stogunu kontrol et; biri bile yetmiyorsa hic siparis olusturma
            foreach (var item in cart.GroupBy(id => id))
            {
                var product = db.Products.Find(item.Key);
                int qty = item.Count();

                if (product == null || !product.IsAvailable)
                {
                    ModelState.AddModelError("", "A dish in your cart is no longer available. Please remove it from your cart.");
                    return Checkout();
                }
                if (product.StockQuantity < qty)
                {
                    ModelState.AddModelError("", "Not enough stock for " + product.ProductName +
                                                 ". Only " + product.StockQuantity + " portion(s) left.");
                    return Checkout();
                }
            }

            // 2) Stok yeterli: her urun icin bir Order satiri ekle ve stogu dus
            foreach (var item in cart.GroupBy(id => id))
            {
                var product = db.Products.Find(item.Key);
                int qty = item.Count();

                db.Orders.Add(new Order
                {
                    CustomerID = customerId,
                    ProductID = item.Key,
                    Quantity = qty,
                    Address = address,
                    IsGift = isGift,
                    Status = "Pending"
                });

                product.StockQuantity -= qty;
            }

            db.SaveChanges();
            Session.Remove("Cart");

            return RedirectToAction("Success");
        }

        [HttpGet]
        public ActionResult Success()
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }
            return View();
        }

        [HttpGet]
        public ActionResult MyOrders()
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            int customerId = (int)Session["CustomerID"];
            var orders = db.Orders
                .Include("Product")
                .Where(o => o.CustomerID == customerId)
                .OrderByDescending(o => o.OrderID)
                .ToList();

            return View(orders);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelByCustomer(int id)
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            int customerId = (int)Session["CustomerID"];
            var order = db.Orders.FirstOrDefault(o => o.OrderID == id && o.CustomerID == customerId);

            if (order != null && order.Status == "Pending")
            {
                order.Status = "Cancelled";

                // Checkout sirasinda dusulen stogu geri ekle
                var product = db.Products.Find(order.ProductID);
                if (product != null)
                {
                    product.StockQuantity += order.Quantity;
                }

                db.SaveChanges();
            }

            return RedirectToAction("MyOrders");
        }
    }
}