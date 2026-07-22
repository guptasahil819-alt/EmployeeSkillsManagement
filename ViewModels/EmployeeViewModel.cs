using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace EmployeeSkillsManagement.ViewModels;

public class EmployeeViewModel
{
    public int Id { get; set; }

   [Required(ErrorMessage = "First name is required")]
    [StringLength(25, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 25 characters")]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "First name can contain only letters")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(25, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 25 characters")]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Last name can contain only letters")]
    public string LastName { get; set; } = "";
    
    [Required(ErrorMessage="Date of Birth is required")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage="Phone is required")]
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage="Enter valid 10 digit phone number")]
    public string Phone { get; set; } = "";

    public List<int> SelectedSkillIds { get; set; } = new();

    public List<SelectListItem> Skills { get; set; } = new();
}