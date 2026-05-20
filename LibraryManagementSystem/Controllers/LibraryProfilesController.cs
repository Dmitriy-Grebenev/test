using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Librarian,Administrator")]
    public class LibraryProfilesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: LibraryProfiles
        public ActionResult Index()
        {
            return View(db.LibraryProfiles.ToList());
        }

        // GET: LibraryProfiles/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryProfile libraryProfile = db.LibraryProfiles.Find(id);
            if (libraryProfile == null)
            {
                return HttpNotFound();
            }
            return View(libraryProfile);
        }

        // GET: LibraryProfiles/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: LibraryProfiles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,Location,Hours,ContactDetails,MaxLoanDays,MaxBorrowableItems")] LibraryProfile libraryProfile)
        {
            if (ModelState.IsValid)
            {
                db.LibraryProfiles.Add(libraryProfile);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(libraryProfile);
        }

        // GET: LibraryProfiles/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryProfile libraryProfile = db.LibraryProfiles.Find(id);
            if (libraryProfile == null)
            {
                return HttpNotFound();
            }
            return View(libraryProfile);
        }

        // POST: LibraryProfiles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,Location,Hours,ContactDetails,MaxLoanDays,MaxBorrowableItems")] LibraryProfile libraryProfile)
        {
            if (ModelState.IsValid)
            {
                db.Entry(libraryProfile).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(libraryProfile);
        }

        // GET: LibraryProfiles/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LibraryProfile libraryProfile = db.LibraryProfiles.Find(id);
            if (libraryProfile == null)
            {
                return HttpNotFound();
            }
            return View(libraryProfile);
        }

        // POST: LibraryProfiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LibraryProfile libraryProfile = db.LibraryProfiles.Find(id);
            db.LibraryProfiles.Remove(libraryProfile);
            db.SaveChanges();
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
