using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class BankruptcyCaseTaxRecordChangedUpdater : IRavenDbUpdater
	{
        private readonly IMediator _mediator;

        public BankruptcyCaseTaxRecordChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
		{
			return item is BankruptcyTaxRecord &&
			       item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((BankruptcyTaxRecord)item).BankruptcyPropertyAccount.BankruptcyTract; // root is Tract not BankruptcyCase
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var bankruptcyTaxRecord = (BankruptcyTaxRecord)item;
            const string key = nameof(BankruptcyTaxRecord.BankruptcyPropertyAccount);
            var index = propertyNames.IndexOf(key);
            var bankruptcyTract = ((BankruptcyPropertyAccount)state[index]).BankruptcyTract;
            var ravenTract = _mediator.ToRavenBankruptcyTract(bankruptcyTract);
            ravenTract.PropertyAccounts = ravenTract.PropertyAccounts.Where(x => x.PropertyAccountId != bankruptcyTaxRecord.Id).ToArray();

            _mediator.SaveToRavenDb(ravenTract);
            bankruptcyTract.SavedToRavenDb = true;

            // the tracts are not stored on the raven bankruptcy case so we don't need to export the case
        }
    }
}