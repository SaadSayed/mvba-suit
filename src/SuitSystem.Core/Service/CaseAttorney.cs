using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    public class CaseAttorney
    {
        public NonMvbaAttorney Attorney { get; set; }
        public Case Case { get; set; }
        public List<Defendant> Defendants { get; set; } = new List<Defendant>();

        public CaseAttorneyKey CreateKey()
        {
            return CreateKey(Attorney, Case);
        }

        private static CaseAttorneyKey CreateKey(NonMvbaAttorney nonMvbaAttorney, Case @case)
        {
            return new CaseAttorneyKey(nonMvbaAttorney, @case);
        }

        public class CaseAttorneyKey
        {
            public CaseAttorneyKey(string caseAttorneyKey)
            {
                var parts = caseAttorneyKey.Split('|');
                BarNumber = parts[0];
                AttorneyName = parts[2];
                CaseId = int.Parse(parts[1]);
            }

            // ReSharper disable once SuggestBaseTypeForParameter
            public CaseAttorneyKey([CanBeNull] NonMvbaAttorney nonMvbaAttorney, [NotNull] Case @case)
            {
                BarNumber = nonMvbaAttorney?.BarNumber ?? "";
                AttorneyName = nonMvbaAttorney?.Name ?? "";
                CaseId = @case.Id;
            }

            public CaseAttorneyKey(string barNumber, int caseId, string attorneyName)
            {
                BarNumber = barNumber ?? "";
                CaseId = caseId;
                AttorneyName = attorneyName ?? "";
            }

            public string BarNumber { get; }
            public int CaseId { get; }
            public string AttorneyName { get; }

            public override string ToString()
            {
                return $"{BarNumber}|{CaseId}|{AttorneyName}";
            }
        }
    }
}