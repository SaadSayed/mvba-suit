using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseCaseFeeChangedUpdater : IRavenDbUpdater
	{
        private readonly IMediator _mediator;

        public SuitCaseCaseFeeChangedUpdater(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
		{
			return item is CaseFee &&
			       item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((CaseFee)item).Case;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var caseFee = (CaseFee)item;
            const string key = nameof(CaseFee.Case);
            var index = propertyNames.IndexOf(key);
            var @case = (Case)state[index];

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            ravenCase.CaseFees = ravenCase.CaseFees.Where(x => x.CaseFeeId != caseFee.Id).ToArray();
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}