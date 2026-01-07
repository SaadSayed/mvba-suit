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
    public class CountyChangedUpdater : IRavenDbUpdater
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(nameof(CountyChangedUpdater));

        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CountyChangedUpdater(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is County &&
                   item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
            var county = (County)item;
            if (county.Id == 0)
            {
                return;
            }
            if (county.SavedToRavenDb)
            {
                return;
            }

            var ravenCounty = _mediator.ToRavenCounty(county);
            _mediator.Send(new SaveRavenCountyToRavenDb.Request(ravenCounty)).Wait();
            county.SavedToRavenDb = true;
            log.Warn("Wrote county to ravendb - id: "+county.Id);
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return item;
        }

        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var county = _mediator.ToRavenCounty((County)item);
            _ravenDbSaveService.Delete(county);
        }
    }
}