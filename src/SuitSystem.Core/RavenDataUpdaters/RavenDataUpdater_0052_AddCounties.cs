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

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0052_AddCounties : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0052_AddCounties(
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
                var counties = _mediator.GetAllCounties();

                if (_ravenDbRepository.Get<RavenCounty>(counties.Last().Key) is null)
                {
                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        foreach (var county in counties)
                        {
                            var ravenCounty = _mediator.ToRavenCounty(county);
                            numCreated++;
                            session.Store(ravenCounty);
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