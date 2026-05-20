using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Librarian,Administrator")]
    public class GenresController : Controller
    {
        private static List<Genre> genres = new List<Genre>
        {
            new Genre { Id = 1, Name = "Fantasy", Description = "Books with magic and imagination." },
            new Genre { Id = 2, Name = "Finance", Description = "Books about money and investment." },
            new Genre { Id = 3, Name = "Self Improvement", Description = "Books for personal growth." },
            new Genre { Id = 4, Name = "Inspiration", Description = "Books that inspire readers." },
            new Genre { Id = 5, Name = "Motivation", Description = "Books about success and mindset." }
        };

        public ActionResult Index()
        {
            return View(genres);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var genre = genres.FirstOrDefault(g => g.Id == id);
            if (genre == null) return HttpNotFound();

            return View(genre);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Genre genre)
        {
            genre.Id = genres.Count + 1;
            genres.Add(genre);
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var genre = genres.FirstOrDefault(g => g.Id == id);
            if (genre == null) return HttpNotFound();

            return View(genre);
        }

        [HttpPost]
        public ActionResult Edit(Genre genre)
        {
            var existingGenre = genres.FirstOrDefault(g => g.Id == genre.Id);

            if (existingGenre != null)
            {
                existingGenre.Name = genre.Name;
                existingGenre.Description = genre.Description;
            }

            return RedirectToAction("Index");
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var genre = genres.FirstOrDefault(g => g.Id == id);
            if (genre == null) return HttpNotFound();

            return View(genre);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var genre = genres.FirstOrDefault(g => g.Id == id);

            if (genre != null)
                genres.Remove(genre);

            return RedirectToAction("Index");
        }
    }
}