using System.ComponentModel.DataAnnotations;
using EmployeeSkillsManagement.Validation;
namespace EmployeeSkillsManagement.Models;

public class Employee
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [StringLength(25, MinimumLength = 2)]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Only letters allowed")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(25, MinimumLength = 2)]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Only letters allowed")]
    public string LastName { get; set; } = "";

    [Required]
    [DataType(DataType.Date)]
    [PastDate]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [Phone]
    public string Phone { get; set; } = "";

    public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
}