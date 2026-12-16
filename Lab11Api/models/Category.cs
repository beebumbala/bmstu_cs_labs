using System.ComponentModel.DataAnnotations;

namespace Lab11Api.models;

public class Category
{
    public short Id { get; set; }

    [Required]
    [StringLength(15)]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    public override string ToString() => $"{Id}; {Name}; {Description}";
}
