using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
	[UsedImplicitly]
	public class SuitCaseChangedUpdater : IRavenDbUpdater
	{
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(nameof(SuitCaseChangedUpdater));

		private readonly IRavenDbSaveService _ravenDbSaveService;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public SuitCaseChangedUpdater(
			IRavenDbSaveService ravenDbSaveService,
			IMediator mediator)
		{
			_ravenDbSaveService = ravenDbSaveService;
			_mediator = mediator;
		}

		public bool IsMatch(DomainEntity item)
		{
			return item is Case &&
				item.Id != 0;
		}

		public void UpdateIndex(DomainEntity item)
		{
			var @case = (Case)item;
			if (@case.Id == 0)
			{
				return;
			}

            if (@case.SavedToRavenDb)
            {
                return;
            }

            var ravenSuitCase = _mediator.ToRavenSuitCase(@case);
            _mediator.Send(new SaveRavenSuitCaseToRavenDb.Request(ravenSuitCase)).Wait();

            // Defendants are stored separately in RavenDB so force their export
            foreach (var defendant in @case.Defendants)
            {
                if (defendant.SavedToRavenDb)
                {
                    continue;
                }

                _mediator.Send(new SaveSuitCaseDefendantToRavenDb.Request(defendant)).Wait(); // sets SavedToRavenDb
            }

            // Tracts are stored separately in RavenDB so force their export
            foreach (var tract in @case.Tracts)
            {
                if (tract.SavedToRavenDb)
                {
                    continue;
                }

                _mediator.Send(new SaveSuitCaseTractToRavenDb.Request(tract)).Wait(); // sets SavedToRavenDb
            }

            @case.SavedToRavenDb = true;

            log.Warn("Wrote suit case to ravendb - id: " + @case.Id + " - ControlNumber: " + @case.ControlNumber + " - CauseNumber: " + (@case.CauseNumber ?? ""));
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
		{
			return item;
		}

		public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
		{
            var @case = (Case)item;
            var ravenSuitCase = _mediator.ToRavenSuitCase(@case);
			_ravenDbSaveService.Delete(ravenSuitCase);

            // tract and defendant are their own aggregate roots
            foreach (var tract in @case.Tracts)
            {
                _mediator.Send(new DeleteSuitCaseTractFromRavenDb.Request(tract)).Wait();
            }
            foreach (var defendant in @case.Defendants)
            {
                _mediator.Send(new DeleteSuitCaseDefendantFromRavenDb.Request(defendant, @case)).Wait();
            }
        }
	}
}