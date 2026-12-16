using System.ComponentModel.DataAnnotations;

namespace Lab12.models;

public class Researcher
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "ФИО")]
    public string Name { get; set; } = "";

    [Required, StringLength(100)]
    [Display(Name = "Специализация")]
    public string Specialty { get; set; } = "";

    public override string ToString() => $"{Name}; {Specialty}";
}
