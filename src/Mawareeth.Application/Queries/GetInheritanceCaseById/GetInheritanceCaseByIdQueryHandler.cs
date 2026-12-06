using Mawareeth.Application.DTOs;
using Mawareeth.Application.Interfaces;
using MediatR;

namespace Mawareeth.Application.Queries.GetInheritanceCaseById;

public sealed class GetInheritanceCaseByIdQueryHandler
    : IRequestHandler<GetInheritanceCaseByIdQuery, InheritanceCaseDto?>
{
    private readonly IInheritanceCaseRepository _repository;

    public GetInheritanceCaseByIdQueryHandler(IInheritanceCaseRepository repository)
    {
        _repository = repository;
    }

    public async Task<InheritanceCaseDto?> Handle(GetInheritanceCaseByIdQuery request, CancellationToken cancellationToken)
    {
        var inheritanceCase = await _repository.GetByIdAsync(request.CaseId, cancellationToken);

        // لو الحالة مش موجودة، أو موجودة بس مش بتاعة المستخدم ده: نرجّع null (مش بنفرّق بينهم)
        // ده مهم أمنيًا — عشان متديش معلومة لمستخدم خبيث إن الـ id ده "موجود بس مش بتاعك"
        if (inheritanceCase is null || inheritanceCase.UserId != request.UserId)
            return null;

        var heirDtos = inheritanceCase.Heirs
            .Select(h => new HeirDto(h.Type.ToString(), h.Count, h.CalculatedShare.ToString(), h.IsBlocked))
            .ToList();

        return new InheritanceCaseDto(inheritanceCase.Id, inheritanceCase.Status.ToString(), heirDtos);
    }
}