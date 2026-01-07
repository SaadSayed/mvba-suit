using System;
using System.Collections.Generic;

namespace SuitSystem.Core.Service
{
    public class CaseAttorneyComparer : IEqualityComparer<CaseAttorney>
    {
        public bool Equals(CaseAttorney x, CaseAttorney y)
        {
            if (x is null || y is null)
            {
                return false;
            }

            var xAttorney = x.Attorney.ToNonNull();
            var yAttorney = y.Attorney.ToNonNull();
            return (xAttorney.BarNumber == yAttorney.BarNumber ||
                    (xAttorney.BarNumber is null && yAttorney.BarNumber is null &&
                     xAttorney.Name == yAttorney.Name)) &&
                   x.Case == y.Case;
        }

        public int GetHashCode(CaseAttorney caseAttorney)
        {
            unchecked
            {
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (caseAttorney is null)
                    // ReSharper disable HeuristicUnreachableCode
                {
                    return typeof(CaseAttorney).GetHashCode() + 397;
                }
                // ReSharper restore HeuristicUnreachableCode

                return HashCode.Combine(caseAttorney.Attorney, caseAttorney.Case);
            }
        }
    }
}