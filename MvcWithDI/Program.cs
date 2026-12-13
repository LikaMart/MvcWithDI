using System.Globalization;
using MvcWithDI.Repositories;
using MvcWithDI.Services;

// რიცხვები ყველგან წერტილით (18.50), რომ ფორმის ვალიდაცია სწორად მუშაობდეს
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ===== Dependency Injection: სერვისების რეგისტრაცია =====
// Singleton - ერთი ობიექტი მთელ აპლიკაციაზე (მეხსიერებაში შენახული სია)
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

// Scoped - ერთი ობიექტი ერთ HTTP request-ზე
builder.Services.AddScoped<IBookService, BookService>();

// Transient - ყოველ inject-ზე ახალი ობიექტი
builder.Services.AddTransient<IGreetingService, GreetingService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
