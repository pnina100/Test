using System.ComponentModel.DataAnnotations;

namespace PeopleApi.Models;

public class Person
{
    public int Id { get; set; }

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

    public string ImagePath { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}