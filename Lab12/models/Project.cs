using System.ComponentModel.DataAnnotations;

namespace Lab12.models;

public class Project
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Название")]
    public string Title { get; set; } = "";

    [StringLength(1000)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    public override string ToString() => $"{Title}; {Description}";
}
