using System.ComponentModel.DataAnnotations;

namespace ECommerce.UseCases.DTOs.Identity;

public class AdderssDto
{
    [Required]
    public string FirstName { get; set; } = default!;

    [Required]
    public string LastName { get; set; } = default!;
    [Required]
    public string Street { get; set; } = default!;
    [Required]
    public string City { get; set; } = default!;
    [Required]
    public string Country { get; set; } = default!;
}
