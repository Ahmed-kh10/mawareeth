using Mawareeth.Domain.Entities;
using Mawareeth.SharedKernel;

namespace Mawareeth.Domain.Services;

public interface IInheritanceCalculator
{
    Result<InheritanceCase> Calculate(InheritanceCase inheritanceCase);
}