using System;
using System.Linq;
using System.Web.Mvc;
using RestaurantWeb.Models;
using RestaurantWeb.ViewModels;

namespace RestaurantWeb.Controllers
{
    public class ReservationController : Controller
    {
        private RestaurantEntities db = new RestaurantEntities();

        private void LoadTablesDropdown(int? selectedId = null)
        {
            var availableTables = db.RestaurantTables
                .Where(t => t.IsAvailable)
                .OrderBy(t => t.TableNumber)
                .ToList();

            ViewBag.Tables = new SelectList(availableTables, "TableID", "TableNumber", selectedId);
            ViewBag.TableDetails = availableTables;
        }

        // MUSTERI: Yeni Rezervasyon Formu
        [HttpGet]
        public ActionResult Create()
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            LoadTablesDropdown();
            return View(new Reservation
            {
                ReservationDate = DateTime.Today,
                GuestCount = 2
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Reservation input)
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            var table = db.RestaurantTables.Find(input.TableID);
            if (table == null || !table.IsAvailable)
            {
                ModelState.AddModelError("TableID", "Please select a valid available table.");
            }

            if (input.ReservationDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("ReservationDate", "Reservation date cannot be in the past.");
            }

            if (string.IsNullOrWhiteSpace(input.TimeSlot))
            {
                ModelState.AddModelError("TimeSlot", "Please select a time slot.");
            }

            if (table != null && (input.GuestCount < 1 || input.GuestCount > table.Capacity))
            {
                ModelState.AddModelError("GuestCount", "Guest count must be between 1 and " + table.Capacity + " for this table.");
            }

            // Ayni masa, tarih ve saat diliminde baska aktif rezervasyon var mi?
            bool alreadyBooked = db.Reservations.Any(r =>
                r.TableID == input.TableID &&
                r.ReservationDate == input.ReservationDate &&
                r.TimeSlot == input.TimeSlot &&
                r.Status != "Cancelled");

            if (alreadyBooked)
            {
                ModelState.AddModelError("", "This table is already reserved for the selected date and time.");
            }

            if (!ModelState.IsValid)
            {
                LoadTablesDropdown(input.TableID);
                return View(input);
            }

            input.CustomerID = (int)Session["CustomerID"];
            input.Status = "Pending";

            db.Reservations.Add(input);
            db.SaveChanges();

            return RedirectToAction("MyReservations");
        }

        // MUSTERI: Kendi Rezervasyonlarini Goruntuleme
        [HttpGet]
        public ActionResult MyReservations()
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            int customerId = (int)Session["CustomerID"];
            var list = db.Reservations
                .Include("RestaurantTable")
                .Where(r => r.CustomerID == customerId)
                .OrderByDescending(r => r.ReservationDate)
                .ToList();

            return View(list);
        }

        // MUSTERI: Bekleyen Rezervasyonu Iptal Etme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelByCustomer(int id)
        {
            if (Session["CustomerID"] == null)
            {
                return RedirectToAction("SignIn", "CustomerAccount");
            }

            int customerId = (int)Session["CustomerID"];
            var res = db.Reservations.FirstOrDefault(r => r.ReservationID == id && r.CustomerID == customerId);
            if (res != null && res.Status == "Pending")
            {
                res.Status = "Cancelled";
                db.SaveChanges();
            }

            return RedirectToAction("MyReservations");
        }

        // ADMIN: Tum Rezervasyonlari ViewModel ile Yonetme (Hafta 12 Yapisi)
        [HttpGet]
        public ActionResult Manage()
        {
            if (Session["AdminID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var rows = db.Reservations
                .OrderByDescending(r => r.ReservationID)
                .Select(r => new ReservationViewModel
                {
                    ReservationID = r.ReservationID,
                    CustomerName = r.Customer.CustomerName,
                    CustomerPhone = r.Customer.Phone,
                    TableNumber = r.RestaurantTable.TableNumber,
                    TableCapacity = r.RestaurantTable.Capacity,
                    ReservationDate = r.ReservationDate,
                    TimeSlot = r.TimeSlot,
                    GuestCount = r.GuestCount,
                    Notes = r.Notes,
                    Status = r.Status
                })
                .ToList();

            return View(rows);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int reservationId, string status)
        {
            if (Session["AdminID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var res = db.Reservations.Find(reservationId);
            if (res == null)
            {
                return HttpNotFound();
            }

            res.Status = status;
            db.SaveChanges();

            return RedirectToAction("Manage");
        }
    }
}