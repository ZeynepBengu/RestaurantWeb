using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;

namespace RestaurantWeb.Controllers
{
    public class ShopController : Controller
    {
        private List<Product> GetSampleProducts()
        {
            return new List<Product>
            {
                new Product
                {
                    ProductID = 1,
                    ProductName = "Chocolate Cake",
                    Price = 140.00m,
                    ImagePath = "~/Content/ProductImages/cake.png",
                    Category = "Cakes",
                    Description = "Rich dark chocolate cake",
                    Ingredients = "Flour, cocoa, eggs, sugar",
                    WeightGrams = 300,
                    StockQuantity = 15,
                    IsAvailable = true
                },
                new Product
                {
                    ProductID = 2,
                    ProductName = "Cheesecake",
                    Price = 120.00m,
                    ImagePath = "~/Content/ProductImages/cheesecake.png",
                    Category = "Cheesecakes",
                    Description = "Creamy baked cheesecake",
                    Ingredients = "Cream cheese, milk, biscuits, eggs",
                    WeightGrams = 250,
                    StockQuantity = 20,
                    IsAvailable = true
                },
                new Product
                {
                    ProductID = 3,
                    ProductName = "Cookie",
                    Price = 35.00m,
                    ImagePath = "~/Content/ProductImages/cookie.png",
                    Category = "Cakes",
                    Description = "Crispy chocolate chip cookie",
                    Ingredients = "Butter, flour, chocolate chips",
                    WeightGrams = 90,
                    StockQuantity = 40,
                    IsAvailable = true
                }
            };
        }

        // GET: /Shop/Index
        public ActionResult Index(string search, string category, string sort)
        {
            var products = GetSampleProducts().Where(p => p.IsAvailable);

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p => p.ProductName.ToLower().Contains(search.ToLower()));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                products = products.Where(p => p.Category == category);
            }

            products = sort == "price"
                ? products.OrderBy(p => p.Price)
                : products.OrderBy(p => p.ProductName);

            return View(products.ToList());
        }

        // GET: /Shop/Details/2
        public ActionResult Details(int id)
        {
            var product = GetSampleProducts().FirstOrDefault(p => p.ProductID == id && p.IsAvailable);
            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }
    }
}