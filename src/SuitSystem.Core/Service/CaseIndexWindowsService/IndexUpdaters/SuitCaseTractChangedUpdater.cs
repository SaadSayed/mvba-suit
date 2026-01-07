using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseTractChangedUpdater : IRavenDbUpdater
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(nameof(SuitCaseTractChangedUpdater));
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
		public SuitCaseTractChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is Tract &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
        {
            var tract = (Tract)item;
            if (tract.SavedToRavenDb)
            {
                return;
            }
            
            _mediator.Send(new SaveSuitCaseTractToRavenDb.Request(tract)).Wait();
            tract.SavedToRavenDb = true;

            var @case = tract.Case;
            log.Warn($"Wrote suit case {@case.ControlNumber} tract to ravendb - id: " + tract.Id + " - AccountNumber: " + tract.AccountNumber);

            if (!@case.SavedToRavenDb)
            {
                var ravenSuitCase = _mediator.ToRavenSuitCase(@case);
                _mediator.Send(new SaveRavenSuitCaseToRavenDb.Request(ravenSuitCase)).Wait();
                @case.SavedToRavenDb = true;
            }
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return (Tract)item;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var tract = (Tract)item;
			const string key = nameof(Tract.Case);
			var index = propertyNames.IndexOf(key);
			var @case = (Case)state[index];
			_mediator.Send(new DeleteSuitCaseTractFromRavenDb.Request(tract)).Wait();

            log.Warn($"Deleted suit case {@case.ControlNumber} tract from ravendb - id: " + tract.Id + " - Account Number: " + tract.AccountNumber);

            // Tracts are not stored on the raven suit case
            // BUT tract JudgmentTotalDue IS stored on the raven suit case
            // SO we need to re-export the case when we delete a tract

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
    }
}