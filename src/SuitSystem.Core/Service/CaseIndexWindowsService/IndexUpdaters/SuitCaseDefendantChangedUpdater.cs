using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseDefendantChangedUpdater : IRavenDbUpdater
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(nameof(SuitCaseTractChangedUpdater));
        private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseDefendantChangedUpdater(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is Defendant &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
        {
            var defendant = (Defendant)item;
            if (defendant.SavedToRavenDb)
            {
                return;
            }
            
            _mediator.Send(new SaveSuitCaseDefendantToRavenDb.Request(defendant)).Wait();
            defendant.SavedToRavenDb = true;

            var @case = defendant.Case;
            log.Warn($"Wrote suit case {@case.ControlNumber} defendant to ravendb - id: " + defendant.Id + " - Name: " + defendant.Name);

            if (!@case.SavedToRavenDb)
            {
                var ravenSuitCase = _mediator.ToRavenSuitCase(@case);
                _mediator.Send(new SaveRavenSuitCaseToRavenDb.Request(ravenSuitCase)).Wait();
                @case.SavedToRavenDb = true;
            }
        }

		public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return (Defendant)item;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
			var defendant = (Defendant)item;
			const string key = nameof(Defendant.Case);
			var index = propertyNames.IndexOf(key);
			var @case = (Case)state[index];
			_mediator.Send(new DeleteSuitCaseDefendantFromRavenDb.Request(defendant, @case)).Wait();

            log.Warn($"Deleted suit case {@case.ControlNumber} defendant from ravendb - id: " + defendant.Id + " - Name: " + defendant.Name);

            // Defendants are not stored on the raven suit case
            // BUT defendant Citation info IS stored on the raven suit case
            // SO we need to re-export the case when we delete a defendant

            var ravenCase = _mediator.ToRavenSuitCase(@case);
            _mediator.SaveToRavenDb(ravenCase);
            @case.SavedToRavenDb = true;
        }
	}
}