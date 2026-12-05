using System.ComponentModel.DataAnnotations;

namespace AutoSzerelo.Shared.Models;

public enum JobCategory
{
    [Display(Name = "Karosszéria")]
    Karosszeria,

    [Display(Name = "Motor")]
    Motor,

    [Display(Name = "Futómű")]
    Futomu,

    [Display(Name = "Fékberendezés")]
    Fekberendezes
}