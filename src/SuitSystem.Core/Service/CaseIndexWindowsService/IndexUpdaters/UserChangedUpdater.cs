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
    public class UserChangedUpdater : IRavenDbUpdater
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(nameof(UserChangedUpdater));

        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UserChangedUpdater(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        public bool IsMatch(DomainEntity item)
        {
            return item is User &&
                   item.Id != 0;
        }

        public void UpdateIndex(DomainEntity item)
        {
            var user = (User)item;
            if (user.Id == 0)
            {
                return;
            }
            if (user.SavedToRavenDb)
            {
                return;
            }
            var ravenUser = _mediator.ToRavenUser(user);
            _mediator.Send(new SaveRavenUserToRavenDb.Request(ravenUser)).Wait();
            log.Warn("Wrote User to ravendb - id: "+user.Id);
        }

        public DomainEntity GetAggregateRoot(DomainEntity item)
        {
            return item;
        }

        public void DeleteFromIndex(DomainEntity item, object[] state, string[] propertyNames)
        {
            var user = _mediator.ToRavenUser((User)item);
            _ravenDbSaveService.Delete(user);
        }
    }
}