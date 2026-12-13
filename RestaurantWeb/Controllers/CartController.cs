using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class CartController : Controller
    {
        private List<Product> GetSampleProducts()
        {
            return new List<Product>
            {
                new Product { ProductID = 1, ProductName = "Chocolate Cake", Price = 140.00m, Category = "Cakes", StockQuantity = 15, IsAvailable = true },
                new Product { ProductID = 2, ProductName = "Cheesecake", Price = 120.00m, Category = "Cheesecakes", StockQuantity = 20, IsAvailable = true },
                new Product { ProductID = 3, ProductName = "Cookie", Price = 35.00m, Category = "Cakes", StockQuantity = 40, IsAvailable = true }
            };
        }

        private int GetActiveCustomerId()
        {
            if (Session["CustomerID"] == null)
            {
                Session["CustomerID"] = 1;
            }
            return (int)Session["CustomerID"];
        }

        private List<int> GetCartIds()
        {
            return Session["Cart"] as List<int> ?? new List<int>();
        }

        private List<Order> GetSessionOrders()
        {
            if (Session["Orders"] == null)
            {
                Session["Orders"] = new List<Order>();
            }
            return (List<Order>)Session["Orders"];
        }

        // GET: /Cart/Index
        public ActionResult Index()
        {
            GetActiveCustomerId();
            var ids = GetCartIds();
            ViewBag.Quantities = ids
                .GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            var allProducts = GetSampleProducts();
            var products = allProducts.Where(p => ids.Contains(p.ProductID)).ToList();

            return View(products);
        }

        // POST: /Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(int productId, int quantity = 1)
        {
            GetActiveCustomerId();
            if (quantity < 1)
            {
                quantity = 1;
            }

            var cart = GetCartIds();
            for (int i = 0; i < quantity; i++)
            {
                cart.Add(productId);
            }

            Session["Cart"] = cart;
            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Remove(int productId)
        {
            GetActiveCustomerId();
            var cart = Session["Cart"] as List<int>;
            if (cart != null)
            {
                cart.RemoveAll(id => id == productId);
                Session["Cart"] = cart;
            }

            return RedirectToAction("Index");
        }

        // GET: /Cart/Checkout
        public ActionResult Checkout()
        {
            GetActiveCustomerId();
            var ids = GetCartIds();
            var products = GetSampleProducts().Where(p => ids.Contains(p.ProductID)).ToList();
            ViewBag.Total = products.Sum(p => p.Price * ids.Count(id => id == p.ProductID));
            return View(products);
        }

        // POST: /Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(string address, bool isGift = false)
        {
            int customerId = GetActiveCustomerId();
            var cart = GetCartIds();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            var orders = GetSessionOrders();
            int nextId = orders.Any() ? orders.Max(o => o.OrderID) + 1 : 101;

            foreach (var item in cart.GroupBy(id => id))
            {
                orders.Add(new Order
                {
                    OrderID = nextId++,
                    CustomerID = customerId,
                    ProductID = item.Key,
                    Quantity = item.Count(),
                    Address = address,
                    IsGift = isGift,
                    Status = "Pending"
                });
            }

            Session["Orders"] = orders;
            Session.Remove("Cart");
            return RedirectToAction("Success");
        }

        // GET: /Cart/Success
        public ActionResult Success()
        {
            GetActiveCustomerId();
            return View();
        }

        // GET: /Cart/MyOrders
        public ActionResult MyOrders()
        {
            int customerId = GetActiveCustomerId();
            var orders = GetSessionOrders()
                .Where(o => o.CustomerID == customerId)
                .OrderByDescending(o => o.OrderID)
                .ToList();

            return View(orders);
        }
    }
}