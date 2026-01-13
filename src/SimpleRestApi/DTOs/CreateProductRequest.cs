using System.ComponentModel.DataAnnotations;

namespace SimpleRestApi.DTOs;

public record CreateProductRequest(
    [Required]
    [MaxLength(200)]
    string Name,

    [MaxLength(1000)]
    string? Description,

    [Required(ErrorMessage = "Price is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive value")]
    decimal? Price
);
