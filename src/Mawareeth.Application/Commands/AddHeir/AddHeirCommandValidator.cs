using Mawareeth.Domain.Enums;
using FluentValidation;

namespace Mawareeth.Application.Commands.AddHeir;

public sealed class AddHeirCommandValidator : AbstractValidator<AddHeirCommand>
{
    public AddHeirCommandValidator()
    {
        RuleFor(x => x.CaseId).NotEmpty();
        RuleFor(x => x.Count).GreaterThan(0);
        RuleFor(x => x.HeirType)
            .Must(type => Enum.TryParse<HeirType>(type, ignoreCase: true, out _))
            .WithMessage("نوع الوارث غير معروف.");
    }
}