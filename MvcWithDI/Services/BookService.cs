using MvcWithDI.Models;
using MvcWithDI.Repositories;

namespace MvcWithDI.Services;

// Service-ის კონტრაქტი - ბიზნეს ლოგიკა, რომელსაც Controller იყენებს.
public interface IBookService
{
    IReadOnlyList<Book> Search(string? query);
    Book? Get(int id);
    void Create(Book book);
    bool Update(Book book);
    bool Delete(int id);
}

// Service იღებს Repository-ს და ILogger-ს კონსტრუქტორით (Constructor Injection).
// დარეგისტრირებულია როგორც Scoped - ერთი ობიექტი ერთ request-ზე.
public class BookService : IBookService
{
    private readonly IBookRepository _repository;
    private readonly ILogger<BookService> _logger;

    public BookService(IBookRepository repository, ILogger<BookService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public IReadOnlyList<Book> Search(string? query)
    {
        var books = _repository.GetAll();

        if (!string.IsNullOrWhiteSpace(query))
        {
            books = books
                .Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                         || b.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return books.OrderBy(b => b.Title).ToList();
    }

    public Book? Get(int id) => _repository.GetById(id);

    public void Create(Book book)
    {
        _repository.Add(book);
        _logger.LogInformation("დაემატა წიგნი: {Title} (Id={Id})", book.Title, book.Id);
    }

    public bool Update(Book book)
    {
        var updated = _repository.Update(book);
        _logger.LogInformation("წიგნის რედაქტირება Id={Id}: {Result}", book.Id, updated);
        return updated;
    }

    public bool Delete(int id)
    {
        var deleted = _repository.Delete(id);
        _logger.LogInformation("წიგნის წაშლა Id={Id}: {Result}", id, deleted);
        return deleted;
    }
}
