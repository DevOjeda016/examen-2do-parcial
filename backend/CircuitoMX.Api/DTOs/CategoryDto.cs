using System.ComponentModel.DataAnnotations;

namespace CircuitoMX.Api.DTOs;

public record CategoryDto(int Id, string Name);

public record CategoryCreateUpdateDto(
    [Required, MaxLength(100)] string Name
);
