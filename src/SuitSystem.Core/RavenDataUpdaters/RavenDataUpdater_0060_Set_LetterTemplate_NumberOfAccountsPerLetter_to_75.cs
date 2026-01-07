using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0060_Set_LetterTemplate_NumberOfAccountsPerLetter_to_75 : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0060_Set_LetterTemplate_NumberOfAccountsPerLetter_to_75(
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
            // bugz: 169599
            Console.WriteLine(GetType().Name + " starts...");

            var numUpdated = 0;
            {

                var items = _mediator.GetAllLetterTemplates();

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    foreach (var item in items)
                    {
                        if (item.MaxNumberOfAccountsPerLetter == 75)
                        {
                            continue;
                        }

                        item.MaxNumberOfAccountsPerLetter = 75;

                        numUpdated++;
                        session.Store(item);
                    }

                    session.SaveChanges(GetType().Name);
                }
            }

            Console.WriteLine("Updated " + numUpdated + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}