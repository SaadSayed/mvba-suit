using System;
using System.Linq;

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
    public class RavenDataUpdater_0054_Change_LetterTemplate_Ids : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0054_Change_LetterTemplate_Ids(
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
            // bugz: 165801
            Console.WriteLine(GetType().Name + " starts...");

            var numUpdated = 0;
            {

                var items = _mediator.GetAllLetterTemplates();

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    foreach (var item in items)
                    {
                        if (!(item.ControlNumber is null))
                        {
                            continue;
                        }

                        item.ControlNumber = new string(item.Name.ToLower().Where(char.IsLetterOrDigit).ToArray());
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