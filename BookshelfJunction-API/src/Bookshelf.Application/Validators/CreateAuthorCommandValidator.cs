using Bookshelf.Application.Commands.Authors;
using FluentValidation;

namespace Bookshelf.Application.Validators
{
    public class CreateAuthorCommandValidator : AbstractValidator<CreateAuthorCommand>
    {
        public CreateAuthorCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.BirthDate).LessThan(DateTime.UtcNow.AddYears(-18));
        }
    }
}
