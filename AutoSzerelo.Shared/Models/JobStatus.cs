using System.ComponentModel.DataAnnotations;

namespace AutoSzerelo.Shared.Models;

public enum JobStatus
{
    [Display(Name = "Felvett Munka")]
    FelvettMunka,
    
    [Display(Name = "Elvégzés alatt")]
    ElvegzesAlatt,
    
    [Display(Name = "Befejezett")]
    Befejezett
}