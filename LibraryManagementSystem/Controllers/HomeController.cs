using System;
using System.Linq;
using System.Web.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private AppDbContext db = new AppDbContext();

        public ActionResult Index()
        {
            // new arrivals
            ViewBag.NewArrivals = db.Books
                .Where(b => b.IsAvailable)
                .OrderByDescending(b => b.DateAdded)
                .Take(6)
                .ToList();

            // popular books
            ViewBag.PopularBooks = db.Books
                .Where(b => b.IsAvailable)
                .OrderByDescending(b => b.BorrowCount)
                .Take(6)
                .ToList();

            // random picks
            ViewBag.RecommendedBooks = db.Books
                .Where(b => b.IsAvailable)
                .OrderBy(b => Guid.NewGuid())
                .Take(4)
                .ToList();

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Library Management System.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Contact page.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}