using System.ComponentModel.DataAnnotations;

namespace CircuitoMX.Api.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    string ImageUrl,
    int CategoryId,
    string CategoryName
);

public record ProductCreateUpdateDto(
    [Required, MaxLength(150)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(0.01, 999999)] decimal Price,
    [Required] string ImageUrl,
    [Required] int CategoryId
);
