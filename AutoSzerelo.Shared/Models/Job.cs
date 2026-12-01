using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoSzerelo.Shared.Models;

public class Job
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Az ügyfél kiválasztása kötelező!")]
    public int CustomerId { get; set; }
    
    [ForeignKey(nameof(CustomerId))]
    public Customer? Customer { get; set; }
    
    [Required(ErrorMessage = "A rendszám megadása kötelező!")]
    [RegularExpression(@"^[A-Z]{3}-[0-9]{3}$", 
        ErrorMessage = "A rendszám formátuma XXX-YYY kell, hogy legyen (pl. ABC-123)!")]
    public string LicensePlate { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Az év megadása kötelező!")]
    [Range(1900, 2026, ErrorMessage = "A gyártási év nem lehet kisebb 1900-nál és nem lehet nagyobb 2026-nál!")]
    public int Year { get; set; }
    
    [Required(ErrorMessage = "A kategória kiválasztása kötelező!")]
    public JobCategory Category { get; set; }
    
    [Required(ErrorMessage = "A hiba leírásának megadása kötelező!")]
    [RegularExpression(@".*\S.*", ErrorMessage = "A leírás nem állhat csak whitespace karakterekből!")]
    public string Description { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "A hiba súlyosságának megadása kötelező!")]
    [Range(1, 10, ErrorMessage = "A súlyosságot 1-től 10-ig kell megadni!")]
    public int Severity { get; set; }
    
    public string? RepairLog { get; set; }

    [Required(ErrorMessage = "Az állapot megadása kötelező!")]
    public JobStatus Status { get; set; } = JobStatus.FelvettMunka;
    
    [NotMapped] 
    public double EstimatedHours { get; set; }
    
    [Required(ErrorMessage = "A kezdési dátum megadása kötelező!")]
    public DateTime StartDate { get; set; } = DateTime.Today;
    
    [NotMapped]
    public DateTime? CalculatedStart { get; set; }
    
    [NotMapped]
    public DateTime? CalculatedEnd { get; set; }
    
    public DateTime? CompletedDate { get; set; }
}