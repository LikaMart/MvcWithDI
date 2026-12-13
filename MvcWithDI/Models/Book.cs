using System.ComponentModel.DataAnnotations;

namespace MvcWithDI.Models;

// Model - წიგნის მონაცემები და ვალიდაციის წესები.
public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "სათაური სავალდებულოა")]
    [StringLength(100)]
    [Display(Name = "სათაური")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "ავტორი სავალდებულოა")]
    [StringLength(100)]
    [Display(Name = "ავტორი")]
    public string Author { get; set; } = string.Empty;

    [Range(1450, 2100, ErrorMessage = "წელი უნდა იყოს 1450-დან 2100-მდე")]
    [Display(Name = "გამოცემის წელი")]
    public int Year { get; set; } = DateTime.Now.Year;

    [Range(0, 10000, ErrorMessage = "ფასი უნდა იყოს 0-დან 10000-მდე")]
    [Display(Name = "ფასი (₾)")]
    public decimal Price { get; set; }
}
