using Mawareeth.Domain.Entities;
using Mawareeth.Domain.Enums;
using Mawareeth.Domain.ValueObjects;
using Mawareeth.SharedKernel;

namespace Mawareeth.Domain.Services;

public sealed class InheritanceCalculator : IInheritanceCalculator
{
    // كل الأنواع الخمسة عشر بقت مدعومة دلوقتي
    private static readonly HeirType[] UnsupportedHeirTypes = Array.Empty<HeirType>();

    public Result<InheritanceCase> Calculate(InheritanceCase inheritanceCase)
    {
        var heirs = inheritanceCase.Heirs.ToDictionary(h => h.Type);

        if (heirs.Count == 0)
            return Result<InheritanceCase>.Failure("لا يوجد ورثة مدخلين في هذه الحالة.");

        var unsupported = heirs.Keys.Intersect(UnsupportedHeirTypes).ToList();
        if (unsupported.Count > 0)
            return Result<InheritanceCase>.Failure(
                $"الأنواع التالية غير مدعومة بعد في المحرك: {string.Join(", ", unsupported)}.");

        if (heirs.ContainsKey(HeirType.Husband) && heirs.ContainsKey(HeirType.Wife))
            return Result<InheritanceCase>.Failure("لا يمكن أن يجتمع زوج وزوجة في نفس حالة الوفاة.");

        var hasSon = heirs.ContainsKey(HeirType.Son);
        var hasDaughter = heirs.ContainsKey(HeirType.Daughter);
        var hasDescendant = hasSon || hasDaughter;
        var hasFather = heirs.ContainsKey(HeirType.Father);
        var hasMother = heirs.ContainsKey(HeirType.Mother);

        var fixedShares = new Dictionary<HeirType, Fraction>();

        var spouseShare = Fraction.Zero;
        if (heirs.ContainsKey(HeirType.Husband))
        {
            spouseShare = hasDescendant ? new Fraction(1, 4) : new Fraction(1, 2);
            fixedShares[HeirType.Husband] = spouseShare;
        }
        else if (heirs.ContainsKey(HeirType.Wife))
        {
            spouseShare = hasDescendant ? new Fraction(1, 8) : new Fraction(1, 4);
            fixedShares[HeirType.Wife] = spouseShare;
        }

        var isGharrawayn = hasFather && hasMother && !hasDescendant && spouseShare.Numerator > 0;

        if (isGharrawayn)
        {
            var remainder = new Fraction(1, 1).Add(spouseShare.Multiply(-1));
            fixedShares[HeirType.Mother] = remainder.Divide(3);
        }
        else if (hasMother)
        {
            fixedShares[HeirType.Mother] = hasDescendant ? new Fraction(1, 6) : new Fraction(1, 3);
        }

        if (hasFather && (hasSon || hasDaughter))
        {
            fixedShares[HeirType.Father] = new Fraction(1, 6);
        }

        if (hasDaughter && !hasSon)
        {
            var daughterCount = heirs[HeirType.Daughter].Count;
            fixedShares[HeirType.Daughter] = daughterCount == 1
                ? new Fraction(1, 2)
                : new Fraction(2, 3);
        }

        var hasFullBrother = heirs.ContainsKey(HeirType.FullBrother);
        var hasFullSister = heirs.ContainsKey(HeirType.FullSister);
        var hasFullSiblings = hasFullBrother || hasFullSister;
        var siblingsBlocked = hasSon || hasFather;

        if (hasFullSiblings && !siblingsBlocked && !hasFullBrother)
        {
            var sisterCount = heirs[HeirType.FullSister].Count;
            if (!hasDaughter)
            {
                fixedShares[HeirType.FullSister] = sisterCount == 1
                    ? new Fraction(1, 2)
                    : new Fraction(2, 3);
            }
        }

        var hasMaternalHalfBrother = heirs.ContainsKey(HeirType.MaternalHalfBrother);
        var hasMaternalHalfSister = heirs.ContainsKey(HeirType.MaternalHalfSister);
        var maternalSiblingsBlocked = hasSon || hasDaughter || hasFather;

        if ((hasMaternalHalfBrother || hasMaternalHalfSister) && !maternalSiblingsBlocked)
        {
            var brotherCount = hasMaternalHalfBrother ? heirs[HeirType.MaternalHalfBrother].Count : 0;
            var sisterCount = hasMaternalHalfSister ? heirs[HeirType.MaternalHalfSister].Count : 0;
            var totalCount = brotherCount + sisterCount;

            var totalShare = totalCount == 1 ? new Fraction(1, 6) : new Fraction(1, 3);
            var eachShare = totalShare.Divide(totalCount);

            if (hasMaternalHalfBrother) fixedShares[HeirType.MaternalHalfBrother] = eachShare;
            if (hasMaternalHalfSister) fixedShares[HeirType.MaternalHalfSister] = eachShare;
        }

        var hasPaternalHalfBrother = heirs.ContainsKey(HeirType.PaternalHalfBrother);
        var hasPaternalHalfSister = heirs.ContainsKey(HeirType.PaternalHalfSister);
        var hasPaternalHalfSiblings = hasPaternalHalfBrother || hasPaternalHalfSister;
        var paternalSiblingsBlocked = siblingsBlocked || hasFullBrother;

        if (hasPaternalHalfSiblings && !paternalSiblingsBlocked && !hasPaternalHalfBrother)
        {
            var sisterCount = heirs[HeirType.PaternalHalfSister].Count;
            var fullSisterTookIndependentShare = hasFullSister && !hasDaughter && !hasFullBrother;

            if (!hasDaughter && !fullSisterTookIndependentShare)
            {
                fixedShares[HeirType.PaternalHalfSister] = sisterCount == 1
                    ? new Fraction(1, 2)
                    : new Fraction(2, 3);
            }
        }

        var hasMaternalGrandmother = heirs.ContainsKey(HeirType.MaternalGrandmother);
        var hasPaternalGrandmother = heirs.ContainsKey(HeirType.PaternalGrandmother);

        var maternalGrandmotherBlocked = hasMother;
        var paternalGrandmotherBlocked = hasMother || hasFather;

        var activeGrandmothers = new List<HeirType>();
        if (hasMaternalGrandmother && !maternalGrandmotherBlocked) activeGrandmothers.Add(HeirType.MaternalGrandmother);
        if (hasPaternalGrandmother && !paternalGrandmotherBlocked) activeGrandmothers.Add(HeirType.PaternalGrandmother);

        if (activeGrandmothers.Count > 0)
        {
            var share = new Fraction(1, 6).Divide(activeGrandmothers.Count);
            foreach (var gm in activeGrandmothers)
                fixedShares[gm] = share;
        }

        var hasPaternalGrandfather = heirs.ContainsKey(HeirType.PaternalGrandfather);
        var grandfatherActsAsFather = hasPaternalGrandfather && !hasFather;

        if (grandfatherActsAsFather)
        {
            if (hasFullSiblings || hasPaternalHalfSiblings)
            {
                return Result<InheritanceCase>.Failure(
                    "اجتماع الجد لأب مع الإخوة (الأشقاء أو لأب) من المسائل الخلافية المعقدة شرعًا — هذه الحالة غير مؤتمتة، يُرجى المراجعة الشرعية اليدوية.");
            }

            if (hasSon || hasDaughter)
            {
                fixedShares[HeirType.PaternalGrandfather] = new Fraction(1, 6);
            }
        }

        var sumFixed = fixedShares.Values.Aggregate(Fraction.Zero, (acc, f) => acc.Add(f));
        if (sumFixed.Numerator > sumFixed.Denominator)
        {
            var scaled = fixedShares.ToDictionary(
                kv => kv.Key,
                kv => new Fraction(kv.Value.Numerator, sumFixed.Numerator));
            fixedShares = scaled;
            sumFixed = new Fraction(1, 1);
        }

        var residue = new Fraction(1, 1).Add(sumFixed.Multiply(-1));

        if (hasSon)
        {
            var sonCount = heirs[HeirType.Son].Count;
            var daughterCount = hasDaughter ? heirs[HeirType.Daughter].Count : 0;
            var units = (sonCount * 2) + daughterCount;

            if (units > 0 && residue.Numerator > 0)
            {
                var unit = residue.Divide(units);
                fixedShares[HeirType.Son] = unit.Multiply(2);
                if (hasDaughter)
                    fixedShares[HeirType.Daughter] = unit;
            }
        }
        else if (hasFather && residue.Numerator > 0)
        {
            var existing = fixedShares.TryGetValue(HeirType.Father, out var f) ? f : Fraction.Zero;
            fixedShares[HeirType.Father] = existing.Add(residue);
        }
        else if (grandfatherActsAsFather && residue.Numerator > 0)
        {
            var existing = fixedShares.TryGetValue(HeirType.PaternalGrandfather, out var gf) ? gf : Fraction.Zero;
            fixedShares[HeirType.PaternalGrandfather] = existing.Add(residue);
        }
        else if (hasFullBrother && residue.Numerator > 0)
        {
            var brotherCount = heirs[HeirType.FullBrother].Count;
            var sisterCount = hasFullSister ? heirs[HeirType.FullSister].Count : 0;
            var units = (brotherCount * 2) + sisterCount;

            if (units > 0)
            {
                var unit = residue.Divide(units);
                fixedShares[HeirType.FullBrother] = unit.Multiply(2);
                if (hasFullSister)
                    fixedShares[HeirType.FullSister] = unit;
            }
        }
        else if (hasPaternalHalfBrother && !hasFullBrother && residue.Numerator > 0)
        {
            var brotherCount = heirs[HeirType.PaternalHalfBrother].Count;
            var sisterCount = hasPaternalHalfSister ? heirs[HeirType.PaternalHalfSister].Count : 0;
            var units = (brotherCount * 2) + sisterCount;

            if (units > 0)
            {
                var unit = residue.Divide(units);
                fixedShares[HeirType.PaternalHalfBrother] = unit.Multiply(2);
                if (hasPaternalHalfSister)
                    fixedShares[HeirType.PaternalHalfSister] = unit;
            }
        }
        else if (hasFullSister && hasDaughter && !fixedShares.ContainsKey(HeirType.FullSister) && residue.Numerator > 0)
        {
            fixedShares[HeirType.FullSister] = residue;
        }
        else if (residue.Numerator > 0)
        {
            return Result<InheritanceCase>.Failure(
                "تبقّى جزء من التركة بلا وارث عاصب (قد تحتاج تطبيق قاعدة الرد) — هذه الحالة غير مؤتمتة بعد، يُرجى المراجعة الشرعية اليدوية.");
        }

        foreach (var heir in inheritanceCase.Heirs)
        {
            if (fixedShares.TryGetValue(heir.Type, out var share))
                heir.AssignShare(share);
            else
                heir.Block();
        }

        inheritanceCase.MarkAsCalculated();
        return Result<InheritanceCase>.Success(inheritanceCase);
    }
}