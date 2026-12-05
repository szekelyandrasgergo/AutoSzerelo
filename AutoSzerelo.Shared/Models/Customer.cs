using System.ComponentModel.DataAnnotations;

namespace AutoSzerelo.Shared.Models;

public class Customer
{
    public int Id {get; set;}
    
    [Required(ErrorMessage = "A név megadása kötelező!")]
    [RegularExpression(@".*\S.*", ErrorMessage = "A név nem állhat csak whitespace karakterekből!")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A lakcím megadása kötelező!")]
    [RegularExpression(@".*\S.*", ErrorMessage = "A lakcím nem állhat csak whitespace karakterekből!")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Az email cím megadása kötelező!")]
    [EmailAddress(ErrorMessage = "Érvénytelen email formátum!")]
    [RegularExpression(@".*\S.*", ErrorMessage = "Az email nem állhat csak whitespace karakterekből!")]
    public string Email { get; set; } = string.Empty;
    
    public DateTime CreatedDate { get; set; } = DateTime.Today;
}