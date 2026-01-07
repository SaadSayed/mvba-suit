using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseTractPropertyAccountChangedUpdater : IRavenDbUpdater
	{
        private readonly IMediator _mediator;

        public SuitCaseTractPropertyAccountChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
		{
			return item is TractPropertyAccount &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((TractPropertyAccount)item).Tract; // root is Tract not Case
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var propertyAccount = (TractPropertyAccount)item;
            const string key = nameof(TractPropertyAccount.Tract);
            var index = propertyNames.IndexOf(key);
            var tract = (Tract)state[index];
            var ravenTract = _mediator.ToRavenSuitCaseTract(tract);
            ravenTract.PropertyAccounts = ravenTract.PropertyAccounts.Where(x => x.PropertyAccountId != propertyAccount.Id).ToArray();

            _mediator.SaveToRavenDb(ravenTract);
            tract.SavedToRavenDb = true;

            if (!propertyAccount.JudgmentTaxRecords.Any())
            {
                return;
            }

            // Tracts are not stored on the raven suit case
            // BUT tract JudgmentTotalDue (from JudgmentTaxRecords) IS stored on the raven suit case
            // SO we need to re-export the case when we delete a tract

            var @case = tract.Case;
            var ravenCase = _mediator.ToRavenSuitCase(@case);
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}