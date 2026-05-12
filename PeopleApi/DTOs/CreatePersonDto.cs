using System.ComponentModel.DataAnnotations;

namespace PeopleApi.DTOs;

public class CreatePersonDto
{
  
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public IFormFile Image { get; set; } = default!;

    public bool IsActive { get; set; } = true;
}