using System;

namespace RestaurantWeb.ViewModels
{
    public class ReservationViewModel
    {
        public int ReservationID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string TableNumber { get; set; }
        public int TableCapacity { get; set; }
        public DateTime ReservationDate { get; set; }
        public string TimeSlot { get; set; }
        public int GuestCount { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
    }
}