using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class BankruptcyCaseTractChangedUpdater : IRavenDbUpdater
	{
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(nameof(BankruptcyCaseTractChangedUpdater));

        private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseTractChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is BankruptcyTract &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			var tract = (BankruptcyTract)item;
            if (tract.SavedToRavenDb)
            {
                return;
            }

            _mediator.Send(new SaveBankruptcyCaseTractToRavenDb.Request(tract)).Wait();
            tract.SavedToRavenDb = true;

            var bankruptcyCase = tract.BankruptcyCase;
            log.Warn($"Wrote bankruptcy case {bankruptcyCase.CaseNumber} tract to ravendb - id: " + tract.Id + " - AccountNumber: " + tract.AccountNumber);

            // the tracts are not stored on the raven bankruptcy case so we don't need to export the case
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return (BankruptcyTract)item;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var tract = (BankruptcyTract)item;
			const string key = nameof(BankruptcyTract.BankruptcyCase);
			var index = propertyNames.IndexOf(key);
			var bankruptcyCase = (BankruptcyCase)state[index];
			_mediator.Send(new DeleteBankruptcyCaseTractFromRavenDb.Request(tract, bankruptcyCase)).Wait();

            log.Warn($"Deleted bankruptcy case {bankruptcyCase.CaseNumber} tract from ravendb - id: " + tract.Id + " - Account Number: " + tract.AccountNumber);

            // the tracts are not stored on the raven bankruptcy case so we don't need to export the case
        }
    }
}