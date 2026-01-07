using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class BankruptcyCaseParticipantAKAChangedUpdater : IRavenDbUpdater
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseParticipantAKAChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is AlternateName &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			var aggregateRoot = (BankruptcyCase)GetAggregateRoot(item);
			if (aggregateRoot.SavedToRavenDb)
			{
				return;
			}
			var @case = _mediator.ToRavenBankruptcyCase(aggregateRoot);
            _mediator.SaveToRavenDb(@case);
            aggregateRoot.SavedToRavenDb = true;
        }

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((AlternateName)item).Participant.BankruptcyCase;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var alternateName = (AlternateName)item;
			const string key = nameof(AlternateName.Participant);
			var index = propertyNames.IndexOf(key);
			var bankruptcyCase = ((Participant)state[index]).BankruptcyCase;
			var ravenCase = _mediator.ToRavenBankruptcyCase(bankruptcyCase);

			var participants = ravenCase.Participants;
			foreach (var participant in participants)
			{
				participant.OtherNames = participant.OtherNames.Where(x => x.AkaId != alternateName.Id).ToArray();
			}
			_mediator.SaveToRavenDb(ravenCase);
			bankruptcyCase.SavedToRavenDb = true;
		}
	}
}