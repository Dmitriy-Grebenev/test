using LibraryManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class BorrowController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private const int DefaultRenewalLimit = 2;
        private const decimal DefaultFinePerDay = 1.50m;

        private LoanPolicy GetLoanPolicy()
        {
            var profile = db.LibraryProfiles.FirstOrDefault();
            return new LoanPolicy
            {
                LoanDurationDays = profile != null ? profile.MaxLoanDays : 14,
                MaximumBorrowableItems = profile != null ? profile.MaxBorrowableItems : 5,
                RenewalLimit = DefaultRenewalLimit,
                OverduePenaltyPerDay = DefaultFinePerDay
            };
        }

        private void UpdateOverdueRecords()
        {
            var today = DateTime.Today;
            var records = db.BorrowRecords.Where(r => r.Status == "Borrowed" && r.ReturnDate == null).ToList()
                .Where(r => r.DueDate.Date < today).ToList();
            foreach (var record in records)
            {
                record.Status = "Overdue";
                db.Entry(record).State = EntityState.Modified;
            }

            if (records.Any())
            {
                db.SaveChanges();
            }
        }

        private decimal CalculateFine(DateTime dueDate, DateTime returnDate)
        {
            if (returnDate.Date <= dueDate.Date)
            {
                return 0;
            }

            var policy = GetLoanPolicy();
            int overdueDays = (returnDate.Date - dueDate.Date).Days;
            return overdueDays * policy.OverduePenaltyPerDay;
        }

        public ActionResult Index()
        {
            return RedirectToAction("MyBorrowedBooks");
        }

        public ActionResult BorrowBook(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Book book = db.Books.Find(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            ViewBag.Policy = GetLoanPolicy();
            return View(book);
        }

        [HttpPost, ActionName("BorrowBook")]
        [ValidateAntiForgeryToken]
        public ActionResult BorrowBookConfirmed(int id)
        {
            var userId = User.Identity.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            Book book = db.Books.Find(id);
            if (book == null)
            {
                return HttpNotFound();
            }

            var policy = GetLoanPolicy();
            int activeBorrowCount = db.BorrowRecords.Count(r => r.ApplicationUserId == userId && (r.Status == "Borrowed" || r.Status == "Overdue") && r.ReturnDate == null);

            if (activeBorrowCount >= policy.MaximumBorrowableItems)
            {
                TempData["Error"] = "You have reached the maximum number of borrowable items.";
                return RedirectToAction("MyBorrowedBooks");
            }

            if (!book.IsAvailable)
            {
                TempData["Error"] = "This book is not available for borrowing. You can reserve it instead.";
                return RedirectToAction("Details", "Books", new { id = id });
            }

            BorrowRecord record = new BorrowRecord
            {
                BookId = book.Id,
                ApplicationUserId = userId,
                BorrowDate = DateTime.Today,
                DueDate = DateTime.Today.AddDays(policy.LoanDurationDays),
                Status = "Borrowed",
                FineAmount = 0
            };

            book.IsAvailable = false;
            db.BorrowRecords.Add(record);
            db.Entry(book).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Success"] = "Book borrowed successfully.";
            return RedirectToAction("MyBorrowedBooks");
        }

        public ActionResult ReturnBook(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var userId = User.Identity.GetUserId();
            BorrowRecord record = db.BorrowRecords.Include(r => r.Book).FirstOrDefault(r => r.Id == id && r.ApplicationUserId == userId);
            if (record == null)
            {
                return HttpNotFound();
            }

            ViewBag.CalculatedFine = CalculateFine(record.DueDate, DateTime.Today);
            return View(record);
        }

        [HttpPost, ActionName("ReturnBook")]
        [ValidateAntiForgeryToken]
        public ActionResult ReturnBookConfirmed(int id)
        {
            var userId = User.Identity.GetUserId();
            BorrowRecord record = db.BorrowRecords.Include(r => r.Book).FirstOrDefault(r => r.Id == id && r.ApplicationUserId == userId);
            if (record == null)
            {
                return HttpNotFound();
            }

            DateTime returnDate = DateTime.Today;
            record.ReturnDate = returnDate;
            record.FineAmount = CalculateFine(record.DueDate, returnDate);
            record.Status = "Returned";

            if (record.Book != null)
            {
                record.Book.IsAvailable = true;
                db.Entry(record.Book).State = EntityState.Modified;
            }

            db.Entry(record).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Success"] = "Book returned successfully. Fine has been calculated if the book was overdue.";
            return RedirectToAction("BorrowingHistory");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Renew(int id)
        {
            var userId = User.Identity.GetUserId();
            BorrowRecord record = db.BorrowRecords.FirstOrDefault(r => r.Id == id && r.ApplicationUserId == userId);
            if (record == null)
            {
                return HttpNotFound();
            }

            var policy = GetLoanPolicy();
            int totalLoanDays = Math.Max(1, (record.DueDate.Date - record.BorrowDate.Date).Days);
            int renewalCount = Math.Max(0, (totalLoanDays / policy.LoanDurationDays) - 1);

            if (record.ReturnDate != null || record.Status == "Returned")
            {
                TempData["Error"] = "Returned books cannot be renewed.";
            }
            else if (renewalCount >= policy.RenewalLimit)
            {
                TempData["Error"] = "Renewal limit has already been reached for this book.";
            }
            else
            {
                record.DueDate = record.DueDate.AddDays(policy.LoanDurationDays);
                record.Status = "Borrowed";
                db.Entry(record).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Book renewed successfully.";
            }

            return RedirectToAction("MyBorrowedBooks");
        }

        public ActionResult MyBorrowedBooks()
        {
            UpdateOverdueRecords();
            string userId = User.Identity.GetUserId();
            var records = db.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.ApplicationUser)
                .Where(r => r.ApplicationUserId == userId && (r.Status == "Borrowed" || r.Status == "Overdue"))
                .OrderBy(r => r.DueDate)
                .ToList();

            ViewBag.Policy = GetLoanPolicy();
            return View(records);
        }

        public ActionResult BorrowingHistory()
        {
            UpdateOverdueRecords();
            string userId = User.Identity.GetUserId();
            var records = db.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.ApplicationUser)
                .Where(r => r.ApplicationUserId == userId)
                .OrderByDescending(r => r.BorrowDate)
                .ToList();

            return View(records);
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
