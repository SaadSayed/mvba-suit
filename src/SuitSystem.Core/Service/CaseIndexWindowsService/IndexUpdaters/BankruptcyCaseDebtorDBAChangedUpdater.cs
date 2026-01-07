using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class BankruptcyCaseDebtorDBAChangedUpdater : IRavenDbUpdater
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseDebtorDBAChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is AlternateBusinessName &&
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
			return ((AlternateBusinessName)item).BankruptcyCase;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var alternateBusinessName = (AlternateBusinessName)item;
			const string key = nameof(AlternateBusinessName.BankruptcyCase);
			var index =  propertyNames.IndexOf(key);
			var o = state[index];
			var bankruptcyCase = (BankruptcyCase)o;
			var @case = _mediator.ToRavenBankruptcyCase(bankruptcyCase);
			@case.OtherBusinessNames = @case.OtherBusinessNames.Where(x => x.DbaId != alternateBusinessName.Id).ToArray();

			_mediator.SaveToRavenDb(@case);
			bankruptcyCase.SavedToRavenDb = true;
		}
	}
}