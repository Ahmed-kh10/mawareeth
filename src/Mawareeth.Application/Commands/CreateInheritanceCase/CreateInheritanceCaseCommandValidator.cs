using FluentValidation;

namespace Mawareeth.Application.Commands.CreateInheritanceCase;

public sealed class CreateInheritanceCaseCommandValidator : AbstractValidator<CreateInheritanceCaseCommand>
{
    public CreateInheritanceCaseCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}