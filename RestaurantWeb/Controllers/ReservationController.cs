using System;
using System.Data.Entity;
using System.Globalization;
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
            var allTables = db.RestaurantTables
                .OrderBy(t => t.Capacity)
                .ThenBy(t => t.TableNumber)
                .ToList();

            var activeTables = allTables.Where(t => t.IsAvailable).ToList();

            ViewBag.Tables = new SelectList(activeTables, "TableID", "TableNumber", selectedId);
            ViewBag.TableDetails = allTables;

            // Bugun ve sonrasi icin iptal edilmemis tum dolu masa-tarih-saat kayitlari
            DateTime today = DateTime.Today;
            var bookedSlots = db.Reservations
                .Where(r => r.Status != "Cancelled" && DbFunctions.TruncateTime(r.ReservationDate) >= today)
                .Select(r => new
                {
                    r.TableID,
                    r.ReservationDate,
                    r.TimeSlot
                })
                .ToList()
                .Select(r => r.TableID + "|" + r.ReservationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "|" + (r.TimeSlot ?? "").Trim())
                .Distinct()
                .ToList();

            ViewBag.BookedSlots = bookedSlots;
        }

        // Kisi sayisina gore uygun tek masa kapasitesi
        private int GetRequiredTableCapacity(int guestCount)
        {
            if (guestCount <= 2) return 2;
            if (guestCount <= 4) return 4;
            if (guestCount <= 6) return 6;
            return 8; // 7, 8, 9 ve 10 kisi icin 8 kisilik masalar
        }

        // 1, 3, 5, 7, 9 ve 10 kisi icin masa secimi zorunlu degil
        private bool IsTableSelectionOptional(int guestCount)
        {
            return guestCount == 1 || guestCount == 3 || guestCount == 5
                || guestCount == 7 || guestCount == 9 || guestCount == 10;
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

            string rawTableId = Request.Form["TableID"];
            bool tableLeftEmpty = string.IsNullOrWhiteSpace(rawTableId);
            bool optionalTable = IsTableSelectionOptional(input.GuestCount);

            if (optionalTable && tableLeftEmpty)
            {
                ModelState.Remove("TableID");
            }

            // 1) Kisi sayisi siniri: 1 - 10 arasi
            if (input.GuestCount < 1 || input.GuestCount > 10)
            {
                ModelState.AddModelError("GuestCount", "Number of guests must be between 1 and 10.");
            }

            // 2) Not alani uzunluk kontrolu (EDMX MaxLength = 250)
            if (!string.IsNullOrEmpty(input.Notes) && input.Notes.Length > 250)
            {
                ModelState.AddModelError("Notes", "Notes cannot exceed 250 characters.");
            }

            // 3) Gecmis tarih kontrolu
            if (input.ReservationDate.Date < DateTime.Today)
            {
                ModelState.AddModelError("ReservationDate", "Reservation date cannot be in the past.");
            }

            // 4) Saat dilimi kontrolu
            string cleanTimeSlot = (input.TimeSlot ?? "").Trim();
            if (string.IsNullOrWhiteSpace(cleanTimeSlot))
            {
                ModelState.AddModelError("TimeSlot", "Please select a time slot.");
            }

            bool hasValidDateAndTime = input.ReservationDate.Date >= DateTime.Today
                                       && !string.IsNullOrWhiteSpace(cleanTimeSlot);
            DateTime targetDate = input.ReservationDate.Date;

            // 5) Masa secimi veya otomatik atama
            RestaurantTable table = null;
            if (input.GuestCount >= 1 && input.GuestCount <= 10)
            {
                int requiredCapacity = GetRequiredTableCapacity(input.GuestCount);

                if (optionalTable && tableLeftEmpty)
                {
                    if (hasValidDateAndTime)
                    {
                        var bookedIds = db.Reservations
                            .Where(r => DbFunctions.TruncateTime(r.ReservationDate) == targetDate
                                     && r.TimeSlot == cleanTimeSlot
                                     && r.Status != "Cancelled")
                            .Select(r => r.TableID)
                            .Distinct()
                            .ToList();

                        // Kullanicinin onayi olmadan VIP ucreti yansimamasi icin once standart (ucretsiz) bos masa secilir
                        table = db.RestaurantTables
                            .Where(t => t.IsAvailable
                                     && t.Capacity == requiredCapacity
                                     && t.ReservationFee == 0
                                     && !bookedIds.Contains(t.TableID))
                            .OrderBy(t => t.TableNumber)
                            .FirstOrDefault();

                        if (table == null)
                        {
                            ModelState.AddModelError(
                                "TableID",
                                "No standard " + requiredCapacity + "-person table is available for the selected date and time. Please select an available VIP table manually or choose another time slot."
                            );
                        }
                    }
                }
                else if (tableLeftEmpty)
                {
                    ModelState.Remove("TableID");
                    ModelState.AddModelError("TableID", "Please select an available " + requiredCapacity + "-person table.");
                }
                else
                {
                    table = db.RestaurantTables.Find(input.TableID);
                    if (table == null || !table.IsAvailable)
                    {
                        ModelState.AddModelError("TableID", "Selected table is not available.");
                    }
                    else if (table.Capacity != requiredCapacity)
                    {
                        ModelState.AddModelError(
                            "TableID",
                            "For " + input.GuestCount + " guest(s), you must select a " + requiredCapacity + "-person table."
                        );
                    }
                    else if (hasValidDateAndTime)
                    {
                        bool alreadyBooked = db.Reservations.Any(r =>
                            r.TableID == input.TableID &&
                            DbFunctions.TruncateTime(r.ReservationDate) == targetDate &&
                            r.TimeSlot == cleanTimeSlot &&
                            r.Status != "Cancelled");

                        if (alreadyBooked)
                        {
                            ModelState.AddModelError("TableID", "This table is already reserved for the selected date and time.");
                        }
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                LoadTablesDropdown(tableLeftEmpty ? (int?)null : input.TableID);
                return View(input);
            }

            string finalNotes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim();
            if (optionalTable && tableLeftEmpty)
            {
                string autoTag = "[Auto-assigned table]";
                if (finalNotes == null)
                {
                    finalNotes = autoTag;
                }
                else if (finalNotes.Length + 3 + autoTag.Length <= 250)
                {
                    finalNotes = finalNotes + " | " + autoTag;
                }
            }

            // Ucret, Status ve CustomerID her zaman sunucu tarafinda atanir
            var reservation = new Reservation
            {
                CustomerID = (int)Session["CustomerID"],
                TableID = table.TableID,
                ReservationDate = targetDate,
                TimeSlot = cleanTimeSlot,
                GuestCount = input.GuestCount,
                Notes = finalNotes,
                Status = "Pending",
                ReservationFee = table.ReservationFee
            };

            db.Reservations.Add(reservation);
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

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}