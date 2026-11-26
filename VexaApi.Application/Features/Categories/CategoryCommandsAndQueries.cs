using FluentValidation;
using MediatR;
using VexaApi.Application.DTOs;
using VexaApi.Domain.Entities;
using VexaApi.Domain.Interfaces;

namespace VexaApi.Application.Features.Categories;

// --- GET ALL ---
public record GetAllCategoriesQuery() : IRequest<List<CategoryDto>>;

public class GetAllCategoriesQueryHandler(ICategoryRepository repository)
    : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var items = await repository.GetAllAsync(cancellationToken);
        return items.Select(c => c.ToDto()).ToList();
    }
}

// --- GET BY ID ---
public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto?>;

public class GetCategoryByIdQueryHandler(ICategoryRepository repository)
    : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
{
    public async Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(request.Id, cancellationToken);
        return category?.ToDto();
    }
}

// --- CREATE ---
public record CreateCategoryCommand(string CategoryName, string? Description, bool IsActive) : IRequest<CategoryDto>;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryName)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(150).WithMessage("Category name cannot exceed 150 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");
    }
}

public class CreateCategoryCommandHandler(ICategoryRepository repository)
    : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var entity = new Category
        {
            CategoryName = request.CategoryName.Trim(),
            Description = request.Description?.Trim(),
            IsActive = request.IsActive,
            CreatedDate = DateTime.UtcNow
        };

        var created = await repository.AddAsync(entity, cancellationToken);
        return created.ToDto();
    }
}

// --- UPDATE ---
public record UpdateCategoryCommand(int Id, string CategoryName, string? Description, bool IsActive) : IRequest<bool>;

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.CategoryName)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class UpdateCategoryCommandHandler(ICategoryRepository repository)
    : IRequestHandler<UpdateCategoryCommand, bool>
{
    public async Task<bool> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (existing is null) return false;

        existing.CategoryName = request.CategoryName.Trim();
        existing.Description = request.Description?.Trim();
        existing.IsActive = request.IsActive;
        existing.ModifiedDate = DateTime.UtcNow;

        await repository.UpdateAsync(existing, cancellationToken);
        return true;
    }
}

// --- DELETE ---
public record DeleteCategoryCommand(int Id) : IRequest<bool>;

public class DeleteCategoryCommandHandler(ICategoryRepository repository)
    : IRequestHandler<DeleteCategoryCommand, bool>
{
    public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (existing is null) return false;

        await repository.DeleteAsync(existing, cancellationToken);
        return true;
    }
}

internal static class CategoryMappings
{
    public static CategoryDto ToDto(this Category c) => new(
        c.CategoryId,
        c.CategoryName,
        c.Description,
        c.IsActive,
        c.CreatedDate,
        c.ModifiedDate
    );
}