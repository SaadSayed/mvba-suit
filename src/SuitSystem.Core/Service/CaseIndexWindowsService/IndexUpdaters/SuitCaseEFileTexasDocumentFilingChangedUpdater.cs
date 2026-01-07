using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseEFileTexasDocumentFilingChangedUpdater : IRavenDbUpdater
	{
        private readonly IMediator _mediator;

        public SuitCaseEFileTexasDocumentFilingChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
		{
			return item is EFileTexasDocumentFiling && item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((EFileTexasDocumentFiling)item).EFileTexasCaseFilingEnvelope.Case;
        }
        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var documentFiling = (EFileTexasDocumentFiling)item;
            const string key = nameof(EFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope);
            var index = propertyNames.IndexOf(key);
            var eFileTexasCaseFilingEnvelope = (EFileTexasCaseFilingEnvelope)state[index];
            var @case = eFileTexasCaseFilingEnvelope.Case;

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            var ravenEnvelope = ravenCase.EFileTexasCaseFilingEnvelopes.FirstOrDefault(x => x.EFileTexasCaseFilingEnvelopeId == eFileTexasCaseFilingEnvelope.Id);
            if (!(ravenEnvelope is null))
            {
                ravenEnvelope.Filings = ravenEnvelope.Filings.Where(x => x.Id != documentFiling.Id).ToArray();
            }

            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
    }
}