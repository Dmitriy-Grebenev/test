using System;
using System.Linq;
using System.Web.Mvc;
using LibraryManagementSystem.Models;
using System.Data.Entity;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Librarian,Administrator")]
    public class ReportsController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index() => View();

        public ActionResult BorrowingTrends()
        {
            // first, get raw data from DB
            var raw = db.BorrowRecords
                .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
                .Select(g => new { Year = g.Key.Year, Month = g.Key.Month, Count = g.Count() })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .Take(12)
                .ToList();  // ← pulls into memory

            // then format in C#
            var trends = raw.Select(x => new BorrowTrend
            {
                Month = x.Year + "-" + x.Month.ToString("D2"),
                Count = x.Count
            }).ToList();

            return View(trends);
        }

        public ActionResult OverdueBooks()
        {
            var overdue = db.BorrowRecords
                .Include(b => b.Book)
                .Include(b => b.ApplicationUser)
                .Where(b => b.DueDate < DateTime.Now && b.ReturnDate == null)
                .ToList();
            return View(overdue);
        }

        public ActionResult ActiveReaders()
        {
            // calculate date first — EF can't translate AddMonths()
            var oneMonthAgo = DateTime.Now.AddMonths(-1);

            var raw = db.BorrowRecords
                .Include(b => b.ApplicationUser)
                .Where(b => b.BorrowDate >= oneMonthAgo)  // plain variable, works
                .GroupBy(b => new { b.ApplicationUserId, b.ApplicationUser.UserName })
                .Select(g => new { Name = g.Key.UserName, BorrowCount = g.Count() })
                .OrderByDescending(r => r.BorrowCount)
                .Take(20)
                .ToList();

            var readers = raw.Select(x => new ActiveReader
            {
                Name = x.Name,
                BorrowCount = x.BorrowCount
            }).ToList();

            return View(readers);
        }

        public ActionResult PopularBooks()
        {
            var popular = db.Books.OrderByDescending(b => b.BorrowCount).Take(20).ToList();
            return View(popular);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}