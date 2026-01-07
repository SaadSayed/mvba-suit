using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseCaseEventChangedUpdater : IRavenDbUpdater
	{

		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseCaseEventChangedUpdater(IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			if (_mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.SourceApp) == Common.Messaging.Constants.SourceApp.MvbaMessageProcessor)
			{
				return false;
			}

			return item is CaseEvent &&
			       item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			throw new System.NotImplementedException("We should only be updating aggregate roots.");
		}

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return ((CaseEvent)item).Case;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var caseEvent = (CaseEvent)item;
            const string key = nameof(CaseEvent.Case);
            var index = propertyNames.IndexOf(key);
            var @case = (Case)state[index];

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            ravenCase.CaseHistory = ravenCase.CaseHistory.Where(x => x.CaseHistoryId != caseEvent.Id).ToArray();
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}