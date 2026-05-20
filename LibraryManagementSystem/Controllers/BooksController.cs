using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        private List<Book> GetSampleBooks()
        {
            return new List<Book>
            {
                new Book
                {
                    Title = "Harry Potter",
                    Author = "J.K. Rowling",
                    Genre = "Fantasy",
                    ISBN = "9780747532743",
                    Description = "A magical adventure story.",
                    ImageUrl = "https://m.media-amazon.com/images/I/81YOuOGFCJL.jpg",
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Rich Dad Poor Dad",
                    Author = "Robert Kiyosaki",
                    Genre = "Finance",
                    ISBN = "9781612680194",
                    Description = "Financial education and wealth mindset.",
                    ImageUrl = "https://m.media-amazon.com/images/I/81bsw6fnUiL.jpg",
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    Genre = "Self Improvement",
                    ISBN = "9780735211292",
                    Description = "Building better habits every day.",
                    ImageUrl = "https://m.media-amazon.com/images/I/91bYsX41DVL.jpg",
                    IsAvailable = true
                },
                new Book
                {
                    Title = "The Power of Now",
                    Author = "Eckhart Tolle",
                    Genre = "Inspiration",
                    ISBN = "9781577314806",
                    Description = "Living in the present moment.",
                    ImageUrl = "https://m.media-amazon.com/images/I/71sBtM3Yi5L.jpg",
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Think and Grow Rich",
                    Author = "Napoleon Hill",
                    Genre = "Motivation",
                    ISBN = "9781585424337",
                    Description = "Classic success mindset book.",
                    ImageUrl = "https://m.media-amazon.com/images/I/71UypkUjStL.jpg",
                    IsAvailable = true
                }
            };
        }

        private void EnsureSampleBooks()
        {
            if (!db.Books.Any())
            {
                foreach (var book in GetSampleBooks())
                {
                    db.Books.Add(book);
                }
                db.SaveChanges();
            }
        }

        public ActionResult Index(string searchString)
        {
            EnsureSampleBooks();
            var books = db.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                string search = searchString.ToLower();
                books = books.Where(b => b.Title.ToLower().Contains(search)
                                      || b.Author.ToLower().Contains(search)
                                      || b.Genre.ToLower().Contains(search)
                                      || b.ISBN.ToLower().Contains(search));
            }

            return View(books.OrderBy(b => b.Title).ToList());
        }

        public ActionResult Details(int? id)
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

            return View(book);
        }

        [Authorize(Roles = "Librarian,Administrator")]
        public ActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Librarian,Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,Author,ISBN,Genre,Description,ImageUrl,IsAvailable")] Book book)
        {
            if (ModelState.IsValid)
            {
                db.Books.Add(book);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(book);
        }

        [Authorize(Roles = "Librarian,Administrator")]
        public ActionResult Edit(int? id)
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

            return View(book);
        }

        [Authorize(Roles = "Librarian,Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,Author,ISBN,Genre,Description,ImageUrl,IsAvailable")] Book book)
        {
            if (ModelState.IsValid)
            {
                db.Entry(book).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(book);
        }

        [Authorize(Roles = "Librarian,Administrator")]
        public ActionResult Delete(int? id)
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

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Book book = db.Books.Find(id);
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
            }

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
