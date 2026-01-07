using System.Linq;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
    [UsedImplicitly]
    public class BankruptcyCaseParticipantSearchIndex : AbstractIndexCreationTask<RavenBankruptcyCase, BankruptcyCaseParticipantSearchIndex.BankruptcyCaseParticipantSearchFields>
    {
        public BankruptcyCaseParticipantSearchIndex()
        {
            Map = bankruptcyCases =>
                from bankruptcyCase in bankruptcyCases
                from participant in bankruptcyCase.Participants
                select new BankruptcyCaseParticipantSearchFields
                {
                    BankruptcyCaseId = bankruptcyCase.BankruptcyCaseId,
                    ParticipantId = participant.ParticipantId,
                };
        }

        public class BankruptcyCaseParticipantSearchFields
        {
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            public int BankruptcyCaseId { get; set; }
            // ReSharper disable once AssignNullToNotNullAttribute
            public int ParticipantId { get; set; }
        }
    }
}