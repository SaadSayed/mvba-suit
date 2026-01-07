using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
    public class SuitCaseEFileTexasCaseFilingEnvelopeChangedUpdater : IRavenDbUpdater
    {
        private readonly IMediator _mediator;

        public SuitCaseEFileTexasCaseFilingEnvelopeChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is EFileTexasCaseFilingEnvelope &&
                   item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return ((EFileTexasCaseFilingEnvelope)item).Case;
        }

        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var envelope = (EFileTexasCaseFilingEnvelope)item;
            const string key = nameof(EFileTexasCaseFilingEnvelope.Case);
            var index = propertyNames.IndexOf(key);
            var @case = (Case)state[index];

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            ravenCase.EFileTexasCaseFilingEnvelopes = ravenCase.EFileTexasCaseFilingEnvelopes.Where(x => x.EFileTexasCaseFilingEnvelopeId != envelope.Id).ToArray();
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}