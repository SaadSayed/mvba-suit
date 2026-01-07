using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public class SuitCaseEFileTexasDocumentChangedUpdater : IRavenDbUpdater
    {
        private readonly IMediator _mediator;

        public SuitCaseEFileTexasDocumentChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is EFileTexasDocument && item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
            throw new System.NotImplementedException("We should only be updating aggregate roots.");
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return ((EFileTexasDocument)item).EFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.Case;
        }
        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var documentFiling = (EFileTexasDocument)item;
            const string key = nameof(EFileTexasDocument.EFileTexasDocumentFiling);
            var index = propertyNames.IndexOf(key);
            var eFileTexasDocumentFiling = (EFileTexasDocumentFiling)state[index];
            var eFileTexasCaseFilingEnvelope = eFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope;
            var @case = eFileTexasCaseFilingEnvelope.Case;

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            var ravenEnvelope = ravenCase.EFileTexasCaseFilingEnvelopes.FirstOrDefault(x => x.EFileTexasCaseFilingEnvelopeId == eFileTexasCaseFilingEnvelope.Id);
            var ravenFiling = ravenEnvelope?.Filings.FirstOrDefault(x => x.Id == eFileTexasDocumentFiling.Id);
            if (!(ravenFiling is null))
            {
                ravenFiling.Documents = ravenFiling.Documents.Where(x => x.Id != documentFiling.Id).ToArray();
            }

            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
    }
}