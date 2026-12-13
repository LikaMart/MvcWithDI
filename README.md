# MVC With DI (ASP.NET Core)

ASP.NET Core MVC აპლიკაცია Dependency Injection-ით - წიგნების კატალოგი
(სია, ძებნა, დამატება, ნახვა, რედაქტირება, წაშლა).

## MVC
| ნაწილი | ფაილი |
|--------|-------|
| **Model** | `Models/Book.cs` - მონაცემები და ვალიდაცია (`[Required]`, `[Range]`) |
| **View** | `Views/Books/` - Index, Details, Create, Edit, Delete, `_BookForm` |
| **Controller** | `Controllers/BooksController.cs`, `Controllers/HomeController.cs` |

## Dependency Injection
ჯაჭვი: `BooksController` → `IBookService` → `IBookRepository`

რეგისტრაცია `Program.cs`-ში - სამივე სიცოცხლის ციკლი:

```csharp
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>(); // ერთი ობიექტი მთელ აპზე
builder.Services.AddScoped<IBookService, BookService>();                 // ერთი ობიექტი ერთ request-ზე
builder.Services.AddTransient<IGreetingService, GreetingService>();      // ყოველ inject-ზე ახალი
```

- `BookService` კონსტრუქტორით იღებს `IBookRepository`-ს და `ILogger<BookService>`-ს.
- `BooksController` კონსტრუქტორით იღებს `IBookService`-ს - `new` არსად გამოიყენება.
- მონაცემები ინახება მეხსიერებაში (`InMemoryBookRepository`), ამიტომ აპის გადატვირთვისას საწყის სიას უბრუნდება.
  ბაზაზე გადასასვლელად საკმარისია ახალი `IBookRepository` რეალიზაცია და `Program.cs`-ში ერთი ხაზის შეცვლა.

## გაშვება
```bash
cd MvcWithDI
dotnet run
```
შემდეგ გახსენი ბრაუზერში მისამართი, რომელსაც ტერმინალი აჩვენებს (მაგ. `http://localhost:5211`), და გადადი **Books** გვერდზე.
