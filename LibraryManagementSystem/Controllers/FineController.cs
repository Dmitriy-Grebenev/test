using LibraryManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class FineController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private const decimal DefaultFinePerDay = 1.50m;

        private decimal CalculateCurrentFine(BorrowRecord record)
        {
            if (record.ReturnDate.HasValue)
            {
                return record.FineAmount;
            }

            if (DateTime.Today <= record.DueDate.Date)
            {
                return record.FineAmount;
            }

            int overdueDays = (DateTime.Today - record.DueDate.Date).Days;
            return overdueDays * DefaultFinePerDay;
        }

        public ActionResult Index()
        {
            string userId = User.Identity.GetUserId();
            var fines = db.BorrowRecords
                .Include(r => r.Book)
                .Include(r => r.ApplicationUser)
                .Where(r => r.ApplicationUserId == userId && (r.FineAmount > 0 || r.Status == "Overdue"))
                .OrderByDescending(r => r.DueDate)
                .ToList();

            foreach (var record in fines)
            {
                record.FineAmount = CalculateCurrentFine(record);
            }

            return View(fines);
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
