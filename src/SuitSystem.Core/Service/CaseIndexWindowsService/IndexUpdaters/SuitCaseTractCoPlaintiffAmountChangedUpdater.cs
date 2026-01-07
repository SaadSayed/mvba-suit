using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public class SuitCaseTractCoPlaintiffAmountChangedUpdater : IRavenDbUpdater
    {
        private readonly IMediator _mediator;

        public SuitCaseTractCoPlaintiffAmountChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is TractCoPlaintiffAmount &&
                   item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
            throw new System.NotImplementedException("We should only be updating aggregate roots.");
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return ((TractCoPlaintiffAmount)item).TractCoPlaintiff.Tract; // root is Tract not Case
        }

        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var coPlaintiffAmount = (TractCoPlaintiffAmount)item;
            const string key = nameof(TractCoPlaintiffAmount.TractCoPlaintiff);
            var index = propertyNames.IndexOf(key);
            var tractCoPlaintiff = (TractCoPlaintiff)state[index];
            var tract = tractCoPlaintiff.Tract;
            var ravenTract = _mediator.ToRavenSuitCaseTract(tract);
            var ravenSuitTractCoPlaintiff = ravenTract.CoPlaintiffs.FirstOrDefault(x => x.CoPlaintiffId == tractCoPlaintiff.Id);
            if (!(ravenSuitTractCoPlaintiff is null))
            {
                ravenSuitTractCoPlaintiff.CoPlaintiffAmounts = ravenSuitTractCoPlaintiff.CoPlaintiffAmounts.Where(x => x.CoPlaintiffAmountId != coPlaintiffAmount.Id).ToArray();
            }

            _mediator.SaveToRavenDb(ravenTract);
            tract.SavedToRavenDb = true;

            // the tracts are not stored on the raven bankruptcy case so we don't need to export the case
        }
    }
}