using MvcWithDI.Models;

namespace MvcWithDI.Repositories;

// მონაცემები ინახება მეხსიერებაში (ბაზის გარეშე).
// დარეგისტრირებულია როგორც Singleton, რომ სია ყველა request-ს შორის
// საერთო იყოს. lock საჭიროა, რადგან ერთ ობიექტს ბევრი request იყენებს.
public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "ვეფხისტყაოსანი", Author = "შოთა რუსთაველი", Year = 1712, Price = 25 },
        new Book { Id = 2, Title = "დიდოსტატის მარჯვენა", Author = "კონსტანტინე გამსახურდია", Year = 1939, Price = 18.5m },
        new Book { Id = 3, Title = "Clean Code", Author = "Robert C. Martin", Year = 2008, Price = 60 },
        new Book { Id = 4, Title = "Dependency Injection in .NET", Author = "Mark Seemann", Year = 2011, Price = 75 }
    };

    private readonly object _lock = new();
    private int _nextId = 5;

    public IReadOnlyList<Book> GetAll()
    {
        lock (_lock) return _books.ToList();
    }

    public Book? GetById(int id)
    {
        lock (_lock) return _books.FirstOrDefault(b => b.Id == id);
    }

    public void Add(Book book)
    {
        lock (_lock)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }
    }

    public bool Update(Book book)
    {
        lock (_lock)
        {
            var index = _books.FindIndex(b => b.Id == book.Id);
            if (index < 0) return false;
            _books[index] = book;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock) return _books.RemoveAll(b => b.Id == id) > 0;
    }
}
