using Mawareeth.Application.Interfaces;
using Mawareeth.Domain.Services;
using MediatR;

namespace Mawareeth.Application.Commands.CalculateInheritance;

public sealed class CalculateInheritanceCommandHandler : IRequestHandler<CalculateInheritanceCommand>
{
    private readonly IInheritanceCaseRepository _repository;
    private readonly IInheritanceCalculator _calculator;
    private readonly IUnitOfWork _unitOfWork;

    public CalculateInheritanceCommandHandler(
        IInheritanceCaseRepository repository,
        IInheritanceCalculator calculator,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _calculator = calculator;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CalculateInheritanceCommand request, CancellationToken cancellationToken)
    {
        var inheritanceCase = await _repository.GetByIdAsync(request.CaseId, cancellationToken)
            ?? throw new InvalidOperationException($"Case {request.CaseId} not found.");

        if (inheritanceCase.UserId != request.UserId)
            throw new UnauthorizedAccessException("لا تملك صلاحية التعديل على هذه الحالة.");

        var result = _calculator.Calculate(inheritanceCase);

        if (result.IsFailure)
            throw new InvalidOperationException(result.Error);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}