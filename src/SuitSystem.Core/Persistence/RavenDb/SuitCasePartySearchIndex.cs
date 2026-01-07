using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    [UsedImplicitly]
    public class SuitCasePartySearchIndex : AbstractIndexCreationTask<RavenSuitCase, SuitCasePartySearchIndex.SuitCasePartySearchFields>
    {
        public SuitCasePartySearchIndex()
        {
            Map = suitCases =>
                from suitCase in suitCases
                from party in suitCase.Parties
                select new SuitCasePartySearchFields
                {
                    PartyId = party.PartyId,
                    SuitCaseId = suitCase.CaseId,
                };
        }

        public class SuitCasePartySearchFields
        {
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int PartyId { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int SuitCaseId { get; set; }
        }
    }
}