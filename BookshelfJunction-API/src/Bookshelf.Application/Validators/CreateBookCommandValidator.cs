using Bookshelf.Application.Commands.Books;
using FluentValidation;

namespace Bookshelf.Application.Validators
{
    public class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
    {
        public CreateBookCommandValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Isbn).NotEmpty().Length(10, 13);
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.Genre).NotEmpty().MaximumLength(100);
            RuleFor(x => x.AuthorId).NotEmpty();
            RuleFor(x => x.PublishedAt).LessThanOrEqualTo(DateTime.UtcNow);
        }
    }
}
