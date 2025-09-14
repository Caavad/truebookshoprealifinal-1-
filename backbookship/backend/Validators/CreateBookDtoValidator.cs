using backend.DTOs;
using FluentValidation;

namespace backend.Validators;

public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
{
    public CreateBookDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Author is required")
            .MaximumLength(100).WithMessage("Author cannot exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.CoverUrl)
            .MaximumLength(500).WithMessage("Cover URL cannot exceed 500 characters");

        RuleFor(x => x.Path)
            .NotEmpty().WithMessage("Path is required")
            .MaximumLength(100).WithMessage("Path cannot exceed 100 characters");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required")
            .MaximumLength(50).WithMessage("Category cannot exceed 50 characters");

        RuleFor(x => x.Rating)
            .InclusiveBetween(0, 5).WithMessage("Rating must be between 0 and 5");

        RuleFor(x => x.StockCount)
            .GreaterThanOrEqualTo(0).WithMessage("Stock count cannot be negative");

        RuleForEach(x => x.Formats)
            .SetValidator(new CreateBookFormatDtoValidator());
    }
}

public class CreateBookFormatDtoValidator : AbstractValidator<CreateBookFormatDto>
{
    public CreateBookFormatDtoValidator()
    {
        RuleFor(x => x.Format)
            .NotEmpty().WithMessage("Format is required")
            .Must(BeValidFormat).WithMessage("Format must be one of: ebook, audiobook, paperback, hardcover");

        RuleFor(x => x.Language)
            .NotEmpty().WithMessage("Language is required")
            .MaximumLength(10).WithMessage("Language cannot exceed 10 characters");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than 0");

        RuleFor(x => x.CoverUrl)
            .MaximumLength(500).WithMessage("Cover URL cannot exceed 500 characters");

        RuleFor(x => x.StockCount)
            .GreaterThanOrEqualTo(0).WithMessage("Stock count cannot be negative");

        RuleFor(x => x.FileSizeMB)
            .GreaterThan(0).When(x => x.FileSizeMB.HasValue).WithMessage("File size must be greater than 0");

        RuleFor(x => x.Pages)
            .GreaterThan(0).When(x => x.Pages.HasValue).WithMessage("Pages must be greater than 0");
    }

    private static bool BeValidFormat(string format)
    {
        var validFormats = new[] { "ebook", "audiobook", "paperback", "hardcover" };
        return validFormats.Contains(format.ToLower());
    }
}
