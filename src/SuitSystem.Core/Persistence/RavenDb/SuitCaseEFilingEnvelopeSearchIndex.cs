using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    [UsedImplicitly]
    public class SuitCaseEFilingEnvelopeSearchIndex : AbstractIndexCreationTask<RavenSuitCase, SuitCaseEFilingEnvelopeSearchIndex.SuitCaseEFilingEnvelopeSearchFields>
    {
        public SuitCaseEFilingEnvelopeSearchIndex()
        {
            Map = suitCases =>
                from suitCase in suitCases
                from envelope in suitCase.EFileTexasCaseFilingEnvelopes
                select new SuitCaseEFilingEnvelopeSearchFields
                {
                    EFileTexasCaseFilingEnvelopeId = envelope.EFileTexasCaseFilingEnvelopeId,
                    SuitCaseId = suitCase.CaseId,
                };
        }

        public class SuitCaseEFilingEnvelopeSearchFields
        {
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int EFileTexasCaseFilingEnvelopeId { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int SuitCaseId { get; set; }
        }
    }
}