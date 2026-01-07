using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	public interface ISearchIndexUpdateBankruptcyCaseAction
	{
		void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames);
		bool IsMatch(DomainEntity item);
		void UpdateIndex(DomainEntity item);
	}

	[UsedImplicitly]
	public class BankruptcyCaseChangedUpdater : IRavenDbUpdater, ISearchIndexUpdateBankruptcyCaseAction
	{
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(nameof(BankruptcyCaseChangedUpdater));

        private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public BankruptcyCaseChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is BankruptcyCase &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			var bankruptcyCase = (BankruptcyCase)GetAggregateRoot(item);
			if (bankruptcyCase.SavedToRavenDb)
			{
				return;
			}
			var ravenBankruptcyCase = _mediator.ToRavenBankruptcyCase(bankruptcyCase);
			_mediator.SaveToRavenDb(ravenBankruptcyCase);

            // Tracts are stored separately in RavenDB so force their export
            foreach (var tract in bankruptcyCase.BankruptcyTracts)
            {
                if (tract.SavedToRavenDb)
                {
                    continue;
                }

                _mediator.Send(new SaveBankruptcyCaseTractToRavenDb.Request(tract)).Wait(); // sets SavedToRavenDb
            }

            bankruptcyCase.SavedToRavenDb = true;
            log.Warn("Wrote bankruptcy case to ravendb - id: " + bankruptcyCase.Id + " - CaseNumber: " + bankruptcyCase.CaseNumber);

            UpdateBankruptcyCaseHashInSqlServer(ravenBankruptcyCase.BankruptcyCaseId, ravenBankruptcyCase.Hash);
        }

		public static void UpdateBankruptcyCaseHashInSqlServer(int bankruptcyCaseId, int bankruptcyCaseHash)
		{
			var saveService = IoCUtility.GetInstance<ISaveService>();
            saveService.ExecuteNonQuery(new SetBankruptcyCaseHash(bankruptcyCaseId, bankruptcyCaseHash));
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return item;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var bankruptcyCase = (BankruptcyCase)item;
            _mediator.Send(new DeleteBankruptcyCaseFromRavenDb.Request(bankruptcyCase)).Wait();

            // tracts are aggregate roots
            foreach (var tract in bankruptcyCase.BankruptcyTracts)
            {
                _mediator.Send(new DeleteBankruptcyCaseTractFromRavenDb.Request(tract, bankruptcyCase)).Wait();
            }
        }
    }
}