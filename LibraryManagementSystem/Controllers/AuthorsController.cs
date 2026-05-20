using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Librarian,Administrator")]
    public class AuthorsController : Controller
    {
        private static List<Author> authors = new List<Author>
        {
            new Author { Id = 1, Name = "J.K. Rowling", Biography = "Author of Harry Potter." },
            new Author { Id = 2, Name = "Robert Kiyosaki", Biography = "Author of Rich Dad Poor Dad." },
            new Author { Id = 3, Name = "James Clear", Biography = "Author of Atomic Habits." },
            new Author { Id = 4, Name = "Eckhart Tolle", Biography = "Author of The Power of Now." },
            new Author { Id = 5, Name = "Napoleon Hill", Biography = "Author of Think and Grow Rich." }
        };

        public ActionResult Index()
        {
            return View(authors);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var author = authors.FirstOrDefault(a => a.Id == id);

            if (author == null)
                return HttpNotFound();

            return View(author);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Author author)
        {
            author.Id = authors.Count + 1;
            authors.Add(author);
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var author = authors.FirstOrDefault(a => a.Id == id);

            if (author == null)
                return HttpNotFound();

            return View(author);
        }

        [HttpPost]
        public ActionResult Edit(Author author)
        {
            var existingAuthor = authors.FirstOrDefault(a => a.Id == author.Id);

            if (existingAuthor != null)
            {
                existingAuthor.Name = author.Name;
                existingAuthor.Biography = author.Biography;
            }

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var author = authors.FirstOrDefault(a => a.Id == id);

            if (author == null)
                return HttpNotFound();

            return View(author);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var author = authors.FirstOrDefault(a => a.Id == id);

            if (author != null)
                authors.Remove(author);

            return RedirectToAction("Index");
        }
    }
}