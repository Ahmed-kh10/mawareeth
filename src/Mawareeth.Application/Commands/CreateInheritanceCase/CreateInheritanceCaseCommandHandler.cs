using Mawareeth.Application.Interfaces;
using Mawareeth.Domain.Entities;
using MediatR;

namespace Mawareeth.Application.Commands.CreateInheritanceCase;

public sealed class CreateInheritanceCaseCommandHandler
    : IRequestHandler<CreateInheritanceCaseCommand, Guid>
{
    private readonly IInheritanceCaseRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateInheritanceCaseCommandHandler(
        IInheritanceCaseRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateInheritanceCaseCommand request, CancellationToken cancellationToken)
    {
        var inheritanceCase = new InheritanceCase(request.UserId);
        await _repository.AddAsync(inheritanceCase, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return inheritanceCase.Id;
    }
}