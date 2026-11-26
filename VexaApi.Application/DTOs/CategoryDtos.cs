namespace VexaApi.Application.DTOs;

public record CategoryDto(
    int CategoryId,
    string CategoryName,
    string? Description,
    bool IsActive,
    DateTime CreatedDate,
    DateTime? ModifiedDate
);

public record CreateCategoryRequest(
    string CategoryName,
    string? Description,
    bool IsActive = true
);

public record UpdateCategoryRequest(
    string CategoryName,
    string? Description,
    bool IsActive
);