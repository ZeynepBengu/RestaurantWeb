namespace RestaurantWeb.ViewModels
{
    public class OrderStatsViewModel
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int PreparingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
    }
}