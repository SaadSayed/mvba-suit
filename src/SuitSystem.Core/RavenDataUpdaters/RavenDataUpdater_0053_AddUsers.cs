using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0053_AddUsers : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0053_AddUsers(
            IRavenDbRepository ravenDbRepository,
            IRepository repository,
            IUnitOfWork unitOfWork,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            Console.WriteLine(GetType().Name + " starts...");

            var numCreated = 0;
            {
                var users = _mediator.Send(new GetAllUsersResolveAliases.Request(ignoreCache: true)).Result;

                if (_ravenDbRepository.Get<RavenUser>(users.Last().Key) is null)
                {
                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        foreach (var user in users)
                        {
                            var ravenUser = _mediator.ToRavenUser(user);
                            numCreated++;
                            session.Store(ravenUser);
                        }

                        session.SaveChanges(GetType().Name);
                    }
                }
            }

            Console.WriteLine("Created " + numCreated + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}