using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class BankruptcyCaseEventChangedUpdater : IRavenDbUpdater
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseEventChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is BankruptcyCaseEvent &&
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
			return ((BankruptcyCaseEvent)item).BankruptcyCase;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var caseEvent = (BankruptcyCaseEvent)item;

			const string key = nameof(BankruptcyCaseEvent.BankruptcyCase);
			var index = propertyNames.IndexOf(key);
			var bankruptcyCase = (BankruptcyCase)state[index];
			var @case = _mediator.ToRavenBankruptcyCase(bankruptcyCase);

			@case.History = @case.History.Where(x => x.CaseHistoryId != caseEvent.Id).ToArray();

			_mediator.SaveToRavenDb(@case);
			bankruptcyCase.SavedToRavenDb = true;
		}
	}
}