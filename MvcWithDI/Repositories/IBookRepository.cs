using MvcWithDI.Models;

namespace MvcWithDI.Repositories;

// Repository-ის კონტრაქტი: მონაცემებთან მუშაობა.
// Service-მა მხოლოდ ეს ინტერფეისი იცის — არა ის, სად ინახება მონაცემები.
public interface IBookRepository
{
    IReadOnlyList<Book> GetAll();
    Book? GetById(int id);
    void Add(Book book);
    bool Update(Book book);
    bool Delete(int id);
}
