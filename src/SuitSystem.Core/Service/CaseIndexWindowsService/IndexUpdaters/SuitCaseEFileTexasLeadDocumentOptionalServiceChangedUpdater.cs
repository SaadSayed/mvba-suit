using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public class SuitCaseEFileTexasLeadDocumentOptionalServiceChangedUpdater : IRavenDbUpdater
    {
        private readonly IMediator _mediator;

        public SuitCaseEFileTexasLeadDocumentOptionalServiceChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is EFileTexasLeadDocumentOptionalService && item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
            throw new System.NotImplementedException("We should only be updating aggregate roots.");
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return ((EFileTexasLeadDocumentOptionalService)item).EFileTexasDocument.EFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.Case;
        }
        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var documentOptionalService = (EFileTexasLeadDocumentOptionalService)item;
            const string key = nameof(EFileTexasLeadDocumentOptionalService.EFileTexasDocument);
            var index = propertyNames.IndexOf(key);
            var eFileTexasDocument = (EFileTexasDocument)state[index];
            var eFileTexasDocumentFiling = eFileTexasDocument.EFileTexasDocumentFiling;
            var eFileTexasCaseFilingEnvelope = eFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope;
            var @case = eFileTexasCaseFilingEnvelope.Case;

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            var ravenEnvelope = ravenCase.EFileTexasCaseFilingEnvelopes.FirstOrDefault(x => x.EFileTexasCaseFilingEnvelopeId == eFileTexasCaseFilingEnvelope.Id);
            var ravenFiling = ravenEnvelope?.Filings.FirstOrDefault(x => x.Id == eFileTexasDocumentFiling.Id);
            var ravenDocument = ravenFiling?.Documents.FirstOrDefault(x => x.Id == eFileTexasDocument.Id);
            if (!(ravenDocument is null))
            {
                ravenDocument.OptionalServices = ravenDocument.OptionalServices.Where(x => x.Code != documentOptionalService.Code).ToArray();
            }

            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
    }
}