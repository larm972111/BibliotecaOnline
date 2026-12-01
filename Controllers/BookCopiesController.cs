using Microsoft.AspNetCore.Mvc;
using BibliotecaOnline.Data; 
using BibliotecaOnline.Models;
using Microsoft.EntityFrameworkCore;


namespace BibliotecaOnline.Controllers
{
    public class BookCopiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookCopiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }
            ViewBag.BookTitle = book.Title;
            var copy = new BookCopy
            {
                BookId = bookId,
            };
            return View(copy);
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookCopy copy)
        {
            var book = await _context.Books.FindAsync(copy.BookId);
            if (book == null)
            {
                return NotFound();
            }

            ViewBag.BookTitle = book.Title;

            if (ModelState.IsValid)
            {
                bool exists = await _context.BookCopies.AnyAsync(c => c.InventoryNumber == copy.InventoryNumber);
                if (exists)
                {
                    ModelState.AddModelError(nameof(copy.InventoryNumber), "Numero di inventario già esistente.");
                    return View(copy);
                }
                
                _context.BookCopies.Add(copy);
                await _context.SaveChangesAsync();
                
                return RedirectToAction("Details", "Books", new { id = copy.BookId });   
            }
            
            return View(copy);
        }
    }
}