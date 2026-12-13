using Microsoft.AspNetCore.Mvc;
using MvcWithDI.Models;
using MvcWithDI.Services;

namespace MvcWithDI.Controllers;

// Controller - იღებს request-ს, იძახებს Service-ს და აბრუნებს View-ს.
// IBookService-ს თავად არ ქმნის (new), DI container აწვდის კონსტრუქტორით.
// ჯაჭვი: BooksController -> IBookService -> IBookRepository
public class BooksController : Controller
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET: /Books?search=...
    public IActionResult Index(string? search)
    {
        ViewData["Search"] = search;
        return View(_bookService.Search(search));
    }

    // GET: /Books/Details/5
    public IActionResult Details(int id)
    {
        var book = _bookService.Get(id);
        return book is null ? NotFound() : View(book);
    }

    // GET: /Books/Create
    public IActionResult Create() => View(new Book());

    // POST: /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Book book)
    {
        if (!ModelState.IsValid)
            return View(book);

        _bookService.Create(book);
        TempData["Message"] = $"წიგნი „{book.Title}“ დაემატა.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Books/Edit/5
    public IActionResult Edit(int id)
    {
        var book = _bookService.Get(id);
        return book is null ? NotFound() : View(book);
    }

    // POST: /Books/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Book book)
    {
        if (id != book.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(book);

        if (!_bookService.Update(book))
            return NotFound();

        TempData["Message"] = $"წიგნი „{book.Title}“ განახლდა.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Books/Delete/5
    public IActionResult Delete(int id)
    {
        var book = _bookService.Get(id);
        return book is null ? NotFound() : View(book);
    }

    // POST: /Books/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (!_bookService.Delete(id))
            return NotFound();

        TempData["Message"] = "წიგნი წაიშალა.";
        return RedirectToAction(nameof(Index));
    }
}
