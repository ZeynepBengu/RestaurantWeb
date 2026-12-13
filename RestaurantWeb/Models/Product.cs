using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RestaurantWeb.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Ingredients { get; set; }
        public int WeightGrams { get; set; }
        public int StockQuantity { get; set; }
        public bool IsAvailable { get; set; }
    }
}