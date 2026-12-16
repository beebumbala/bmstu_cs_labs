using System.ComponentModel.DataAnnotations;

namespace Lab12.models;

public class Experiment
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Название")]
    public string Title { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Дата")]
    public DateTime Date { get; set; } = DateTime.Today;

    [StringLength(1000)]
    [Display(Name = "Результат")]
    public string? Result { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Сотрудник")]
    public int ResearcherId { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Проект")]
    public int ProjectId { get; set; }

    public Researcher? Researcher { get; set; }
    public Project? Project { get; set; }

    public override string ToString() =>
        $"{Title}; {Date:dd.MM.yyyy}\n{Researcher?.Name}; {Project?.Title}";
}
