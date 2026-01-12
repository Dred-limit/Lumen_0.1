using System.ComponentModel.DataAnnotations;

namespace Lumen.Models;

public class Collection
{
    public int Id { get; set; }
    public string? Title { get; set; }

    [DataType(DataType.Date)]
    public DateTime DateCreation { get; set; }

    public string? Category { get; set; }
    public string? Topic { get; set; }
}
