namespace RestaurantWeb.ViewModels
{
    public class OrderViewModel
    {
        public int OrderID { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public string Address { get; set; }
        public bool IsGift { get; set; }
        public string Status { get; set; }
    }
}