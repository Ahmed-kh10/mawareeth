using Mawareeth.Application.Interfaces;
using Mawareeth.Domain.Enums;
using MediatR;

namespace Mawareeth.Application.Commands.AddHeir;

public sealed class AddHeirCommandHandler : IRequestHandler<AddHeirCommand>
{
    private readonly IInheritanceCaseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AddHeirCommandHandler(IInheritanceCaseRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(AddHeirCommand request, CancellationToken cancellationToken)
    {
        var inheritanceCase = await _repository.GetByIdAsync(request.CaseId, cancellationToken)
            ?? throw new InvalidOperationException($"Case {request.CaseId} not found.");

        if (inheritanceCase.UserId != request.UserId)
            throw new UnauthorizedAccessException("لا تملك صلاحية التعديل على هذه الحالة.");

        var heirType = Enum.Parse<HeirType>(request.HeirType, ignoreCase: true);
        inheritanceCase.AddHeir(heirType, request.Count);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}