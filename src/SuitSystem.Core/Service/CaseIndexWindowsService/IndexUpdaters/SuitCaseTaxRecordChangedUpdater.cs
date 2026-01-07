using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseTaxRecordChangedUpdater : IRavenDbUpdater
    {
        private readonly IMediator _mediator;

        public SuitCaseTaxRecordChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
		{
			return item is TractTaxRecord &&
			       item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((TractTaxRecord)item).TractPropertyAccount.Tract; // root is Tract not Case
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var taxRecord = (TractTaxRecord)item;
            const string key = nameof(TractTaxRecord.TractPropertyAccount);
            var index = propertyNames.IndexOf(key);
            var tract = ((TractPropertyAccount)state[index]).Tract;
            var ravenTract = _mediator.ToRavenSuitCaseTract(tract);
            var ravenPropertyAccount = ravenTract.PropertyAccounts.FirstOrDefault(x => x.PropertyAccountId == taxRecord.Id);
            if (!(ravenPropertyAccount is null))
            {
                ravenPropertyAccount.TaxRecords = ravenPropertyAccount.TaxRecords.Where(x => x.TaxRecordId != taxRecord.Id).ToArray();
            }

            _mediator.SaveToRavenDb(ravenTract);
            tract.SavedToRavenDb = true;

            // the tracts are not stored on the raven bankruptcy case so we don't need to export the case
        }
    }
}