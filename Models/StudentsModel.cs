using System.ComponentModel.DataAnnotations;
namespace SMS.Models
{
 public class Students
 {
 public int Id { get; set; }

 [Required]
 public  string? Name { get; set; }

 public string? Address { get; set; }

 public int Number { get; set; }

public string? Grade { get; set; }

public string? Gender { get; set; }
 }
}