using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Full Name")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(15)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Range(1, 10000000)]
    public decimal Salary { get; set; }

    [Display(Name = "Joining Date")]
    [DataType(DataType.Date)]
    public DateTime JoiningDate { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    public Department? Department { get; set; }
}
