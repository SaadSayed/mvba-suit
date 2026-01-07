using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public class SuitCaseTractCoPlaintiffChangedUpdater : IRavenDbUpdater
    {
        private readonly IMediator _mediator;

        public SuitCaseTractCoPlaintiffChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is TractCoPlaintiff &&
                   item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
            throw new System.NotImplementedException("We should only be updating aggregate roots.");
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return ((TractCoPlaintiff)item).Tract; // root is Tract not Case
        }

        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var tractCoPlaintiff = (TractCoPlaintiff)item;
            const string key = nameof(TractCoPlaintiff.Tract);
            var index = propertyNames.IndexOf(key);
            var tract = (Tract)state[index];
            var ravenTract = _mediator.ToRavenSuitCaseTract(tract);
            ravenTract.CoPlaintiffs = ravenTract.CoPlaintiffs.Where(x => x.CoPlaintiffId != tractCoPlaintiff.Id).ToArray();

            _mediator.SaveToRavenDb(ravenTract);
            tract.SavedToRavenDb = true;

            // the tracts are not stored on the raven bankruptcy case so we don't need to export the case
        }
    }
}