using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCasePartyChangedUpdater : IRavenDbUpdater
	{
        private readonly IMediator _mediator;

        public SuitCasePartyChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
		{
			return item is Party &&
			       item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((Party)item).Case;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var party = (Party)item;
            const string key = nameof(Party.Case);
            var index = propertyNames.IndexOf(key);
            var @case = (Case)state[index];

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            ravenCase.Parties = ravenCase.Parties.Where(x => x.PartyId != party.Id).ToArray();
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}