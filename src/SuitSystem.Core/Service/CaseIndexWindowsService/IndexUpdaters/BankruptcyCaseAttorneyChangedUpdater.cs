using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class BankruptcyCaseAttorneyChangedUpdater : IRavenDbUpdater
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseAttorneyChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is BankruptcyAttorney &&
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
			return ((BankruptcyAttorney)item).BankruptcyCase;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var bankruptcyAttorney = (BankruptcyAttorney)item;
			const string key = nameof(BankruptcyAttorney.BankruptcyCase);
			var index = propertyNames.IndexOf(key);
			var bankruptcyCase = (BankruptcyCase)state[index];
			var @case = _mediator.ToRavenBankruptcyCase(bankruptcyCase);
			@case.Attorneys = @case.Attorneys.Where(x => x.BankruptcyAttorneyId != bankruptcyAttorney.Id).ToArray();

			_mediator.SaveToRavenDb(@case);
			bankruptcyCase.SavedToRavenDb = true;
		}
	}
}