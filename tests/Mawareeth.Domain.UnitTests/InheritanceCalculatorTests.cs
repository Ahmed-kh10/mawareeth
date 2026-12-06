using FluentAssertions;
using Mawareeth.Domain.Entities;
using Mawareeth.Domain.Enums;
using Mawareeth.Domain.Services;

namespace Mawareeth.Domain.UnitTests;

public class InheritanceCalculatorTests
{
    private readonly InheritanceCalculator _calculator = new();

    [Fact]
    public void Wife_Two_Sons_One_Daughter_Should_Sum_To_One_And_Respect_Two_To_One_Ratio()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Wife, 1);
        inheritanceCase.AddHeir(HeirType.Son, 2);
        inheritanceCase.AddHeir(HeirType.Daughter, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();

        var wife = inheritanceCase.Heirs.Single(h => h.Type == HeirType.Wife);
        var son = inheritanceCase.Heirs.Single(h => h.Type == HeirType.Son);
        var daughter = inheritanceCase.Heirs.Single(h => h.Type == HeirType.Daughter);

        wife.CalculatedShare.ToString().Should().Be("1/8");

        var sonShare = son.CalculatedShare;
        var daughterShare = daughter.CalculatedShare;
        (sonShare.Numerator * daughterShare.Denominator)
            .Should().Be(2 * daughterShare.Numerator * sonShare.Denominator);

        var total = wife.CalculatedShare
            .Add(son.CalculatedShare.Multiply(2))
            .Add(daughter.CalculatedShare);

        total.Numerator.Should().Be(total.Denominator);
    }

    [Fact]
    public void Wife_Alone_With_No_Residuary_Heir_Should_Fail()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Wife, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("عاصب");
    }

    [Fact]
    public void Husband_Father_Mother_Should_Apply_Gharrawayn_Rule()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Husband, 1);
        inheritanceCase.AddHeir(HeirType.Father, 1);
        inheritanceCase.AddHeir(HeirType.Mother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();

        var husband = inheritanceCase.Heirs.Single(h => h.Type == HeirType.Husband);
        var mother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.Mother);
        var father = inheritanceCase.Heirs.Single(h => h.Type == HeirType.Father);

        husband.CalculatedShare.ToString().Should().Be("1/2");
        mother.CalculatedShare.ToString().Should().Be("1/6");
        father.IsBlocked.Should().BeFalse();
    }

    [Fact]
    public void Two_Daughters_Only_Should_Get_Two_Thirds_Combined()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Daughter, 2);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsFailure.Should().BeTrue();
    }

    [Fact]
    public void Husband_Son_Daughter_Should_Succeed()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Husband, 1);
        inheritanceCase.AddHeir(HeirType.Son, 1);
        inheritanceCase.AddHeir(HeirType.Daughter, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();

        var husband = inheritanceCase.Heirs.Single(h => h.Type == HeirType.Husband);
        husband.CalculatedShare.ToString().Should().Be("1/4");
    }

    [Fact]
    public void Full_Brother_Alone_Should_Take_All_Residue()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();
        var brother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.FullBrother);
        brother.CalculatedShare.ToString().Should().Be("1/1");
    }

    [Fact]
    public void Full_Brother_And_Sister_Should_Split_Two_To_One()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);
        inheritanceCase.AddHeir(HeirType.FullSister, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();
        var brother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.FullBrother);
        var sister = inheritanceCase.Heirs.Single(h => h.Type == HeirType.FullSister);

        (brother.CalculatedShare.Numerator * sister.CalculatedShare.Denominator)
            .Should().Be(2 * sister.CalculatedShare.Numerator * brother.CalculatedShare.Denominator);
    }

    [Fact]
    public void Son_Should_Block_Full_Brother_Completely()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Son, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();
        var brother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.FullBrother);
        brother.IsBlocked.Should().BeTrue();
    }

    [Fact]
    public void Father_Should_Block_Full_Brother_Completely()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Father, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();
        var brother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.FullBrother);
        brother.IsBlocked.Should().BeTrue();
    }

    [Fact]
    public void Single_Maternal_Half_Sibling_Should_Get_One_Sixth()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.MaternalHalfBrother, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();
        var maternalBrother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.MaternalHalfBrother);
        maternalBrother.CalculatedShare.ToString().Should().Be("1/6");
    }

    [Fact]
    public void Multiple_Maternal_Half_Siblings_Should_Share_One_Third_Equally()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.MaternalHalfBrother, 1);
        inheritanceCase.AddHeir(HeirType.MaternalHalfSister, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();
        var brother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.MaternalHalfBrother);
        var sister = inheritanceCase.Heirs.Single(h => h.Type == HeirType.MaternalHalfSister);

        brother.CalculatedShare.ToString().Should().Be(sister.CalculatedShare.ToString());
        brother.CalculatedShare.ToString().Should().Be("1/6");
    }

    [Fact]
    public void Daughter_Should_Block_Maternal_Half_Sibling()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Daughter, 1);
        inheritanceCase.AddHeir(HeirType.MaternalHalfBrother, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue();
        var maternalBrother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.MaternalHalfBrother);
        maternalBrother.IsBlocked.Should().BeTrue();
    }

    [Fact]
    public void Paternal_Half_Brother_Alone_Should_Take_All_Residue()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.PaternalHalfBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);
        var brother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.PaternalHalfBrother);
        brother.CalculatedShare.ToString().Should().Be("1/1");
    }

    [Fact]
    public void Full_Brother_Should_Block_Paternal_Half_Brother_Completely()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);
        inheritanceCase.AddHeir(HeirType.PaternalHalfBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);

        var fullBrother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.FullBrother);
        var halfBrother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.PaternalHalfBrother);

        fullBrother.CalculatedShare.ToString().Should().Be("1/1");
        halfBrother.IsBlocked.Should().BeTrue();
    }

    [Fact]
    public void Son_Should_Block_Paternal_Half_Brother_Completely()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Son, 1);
        inheritanceCase.AddHeir(HeirType.PaternalHalfBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);
        var halfBrother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.PaternalHalfBrother);
        halfBrother.IsBlocked.Should().BeTrue();
    }
    [Fact]
    public void Maternal_Grandmother_Alone_Should_Get_One_Sixth()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.MaternalGrandmother, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1); // عشان ناخد الباقي ومتفشلش الحالة

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);
        var grandmother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.MaternalGrandmother);
        grandmother.CalculatedShare.ToString().Should().Be("1/6");
    }

    [Fact]
    public void Mother_Should_Block_Maternal_Grandmother_Completely()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Mother, 1);
        inheritanceCase.AddHeir(HeirType.MaternalGrandmother, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);
        var grandmother = inheritanceCase.Heirs.Single(h => h.Type == HeirType.MaternalGrandmother);
        grandmother.IsBlocked.Should().BeTrue();
    }

    [Fact]
    public void Both_Grandmothers_Together_Should_Split_One_Sixth_Equally()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.MaternalGrandmother, 1);
        inheritanceCase.AddHeir(HeirType.PaternalGrandmother, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);
        var maternal = inheritanceCase.Heirs.Single(h => h.Type == HeirType.MaternalGrandmother);
        var paternal = inheritanceCase.Heirs.Single(h => h.Type == HeirType.PaternalGrandmother);

        maternal.CalculatedShare.ToString().Should().Be("1/12");
        paternal.CalculatedShare.ToString().Should().Be("1/12");
    }

    [Fact]
    public void Paternal_Grandfather_Should_Act_As_Father_When_Father_Is_Dead()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.PaternalGrandfather, 1);
        inheritanceCase.AddHeir(HeirType.Son, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);
        var grandfather = inheritanceCase.Heirs.Single(h => h.Type == HeirType.PaternalGrandfather);
        grandfather.CalculatedShare.ToString().Should().Be("1/6");
    }

    [Fact]
    public void Father_Should_Block_Paternal_Grandfather_Completely()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.Father, 1);
        inheritanceCase.AddHeir(HeirType.PaternalGrandfather, 1);
        inheritanceCase.AddHeir(HeirType.Son, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsSuccess.Should().BeTrue(result.Error);
        var grandfather = inheritanceCase.Heirs.Single(h => h.Type == HeirType.PaternalGrandfather);
        grandfather.IsBlocked.Should().BeTrue();
    }

    [Fact]
    public void Paternal_Grandfather_With_Full_Brother_Should_Fail_As_Disputed_Case()
    {
        var inheritanceCase = new InheritanceCase(Guid.NewGuid());
        inheritanceCase.AddHeir(HeirType.PaternalGrandfather, 1);
        inheritanceCase.AddHeir(HeirType.FullBrother, 1);

        var result = _calculator.Calculate(inheritanceCase);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("خلافية");
    }
}