using LibraryManagementSystem.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: BorrowRecords
        [Authorize(Roles = "Librarian,Administrator")]
        public async Task<ActionResult> Index()
        {
            var borrowRecords = db.BorrowRecords.Include(b => b.Book).Include(b => b.ApplicationUser);
            return View(await borrowRecords.ToListAsync());
        }

        // GET: BorrowRecords/Details/5
        [Authorize(Roles = "Librarian,Administrator")]
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BorrowRecord borrowRecord = await db.BorrowRecords.FindAsync(id);
            if (borrowRecord == null)
            {
                return HttpNotFound();
            }
            return View(borrowRecord);
        }

        // GET: BorrowRecords/Create
        public ActionResult Create()
        {
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title");
            return View();
        }

        // POST: BorrowRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,BookId,ApplicationUserId,BorrowDate,DueDate,ReturnDate,FineAmount,Status")] BorrowRecord borrowRecord)
        {
            if (ModelState.IsValid)
            {
                var book = db.Books.Find(borrowRecord.BookId);
                if (book != null && book.IsAvailable)
                {
                    borrowRecord.BorrowDate = DateTime.Now;
                    var profile = db.LibraryProfiles.FirstOrDefault();
                    int days = profile != null ? profile.MaxLoanDays : 14;
                    borrowRecord.DueDate = DateTime.Now.AddDays(days);
                    borrowRecord.Status = "Borrowed";
                    borrowRecord.ApplicationUserId = User.Identity.GetUserId();

                    book.IsAvailable = false;
                    db.Entry(book).State = EntityState.Modified;

                    db.BorrowRecords.Add(borrowRecord);
                    await db.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
            }

            ViewBag.BookId = new SelectList(db.Books, "Id", "Title", borrowRecord.BookId);
            return View(borrowRecord);
        }

        // GET: BorrowRecords/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BorrowRecord borrowRecord = await db.BorrowRecords.FindAsync(id);
            if (borrowRecord == null)
            {
                return HttpNotFound();
            }
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title", borrowRecord.BookId);
            return View(borrowRecord);
        }

        // POST: BorrowRecords/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,BookId,ApplicationUserId,BorrowDate,DueDate,ReturnDate,FineAmount,Status")] BorrowRecord borrowRecord)
        {
            if (ModelState.IsValid)
            {
                if (borrowRecord.Status == "Returned" || borrowRecord.ReturnDate.HasValue)
                {
                    var book = db.Books.Find(borrowRecord.BookId);
                    if (book != null)
                    {
                        book.IsAvailable = true;
                        db.Entry(book).State = EntityState.Modified;
                    }

                    if (borrowRecord.ReturnDate > borrowRecord.DueDate)
                    {
                        TimeSpan overdue = borrowRecord.ReturnDate.Value - borrowRecord.DueDate;
                        borrowRecord.FineAmount = overdue.Days * 1.5m;
                    }
                }

                db.Entry(borrowRecord).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.BookId = new SelectList(db.Books, "Id", "Title", borrowRecord.BookId);
            return View(borrowRecord);
        }

        // GET: BorrowRecords/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            BorrowRecord borrowRecord = await db.BorrowRecords.FindAsync(id);
            if (borrowRecord == null)
            {
                return HttpNotFound();
            }
            return View(borrowRecord);
        }

        // POST: BorrowRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            BorrowRecord borrowRecord = await db.BorrowRecords.FindAsync(id);
            db.BorrowRecords.Remove(borrowRecord);
            await db.SaveChangesAsync();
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