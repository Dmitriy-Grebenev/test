using LibraryManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class ReservationController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            string userId = User.Identity.GetUserId();
            var reservations = db.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.ApplicationUser)
                .Where(r => r.ApplicationUserId == userId && r.Status == "Reserved")
                .OrderByDescending(r => r.BorrowDate)
                .ToList();

            return View(reservations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReserveBook(int id)
        {
            string userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            Book book = db.Books.Find(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            bool alreadyActive = db.BorrowRecords.Any(r => r.BookId == id && r.ApplicationUserId == userId && (r.Status == "Reserved" || r.Status == "Borrowed" || r.Status == "Overdue") && r.ReturnDate == null);
            if (alreadyActive)
            {
                TempData["Error"] = "You already have an active borrowing or reservation record for this book.";
                return RedirectToAction("Index");
            }

            BorrowRecord reservation = new BorrowRecord
            {
                BookId = book.Id,
                ApplicationUserId = userId,
                BorrowDate = DateTime.Today,
                DueDate = DateTime.Today,
                Status = "Reserved",
                FineAmount = 0
            };

            book.IsAvailable = false;
            db.BorrowRecords.Add(reservation);
            db.Entry(book).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Success"] = "Book reserved successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelReservation(int id)
        {
            string userId = User.Identity.GetUserId();
            BorrowRecord reservation = db.BorrowRecords.Include(r => r.Book).FirstOrDefault(r => r.Id == id && r.ApplicationUserId == userId && r.Status == "Reserved");
            if (reservation == null)
            {
                return HttpNotFound();
            }

            if (reservation.Book != null)
            {
                reservation.Book.IsAvailable = true;
                db.Entry(reservation.Book).State = EntityState.Modified;
            }

            db.BorrowRecords.Remove(reservation);
            db.SaveChanges();

            TempData["Success"] = "Reservation cancelled.";
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
