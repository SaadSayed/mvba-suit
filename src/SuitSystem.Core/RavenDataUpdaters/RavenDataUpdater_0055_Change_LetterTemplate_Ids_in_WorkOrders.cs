using System;
using System.Collections.Generic;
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
    public class RavenDataUpdater_0055_Change_LetterTemplate_Ids_in_WorkOrders : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0055_Change_LetterTemplate_Ids_in_WorkOrders(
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
            var letterTemplates = _mediator.GetAllLetterTemplates().ToDictionary(x=>x.Name);

            var numUpdated = 0;
            var numUnmatched = 0;
            {
                IList<RavenWorkOrder> items;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = _ravenDbRepository.Query<RavenWorkOrder, WorkOrdersByJurisdictionIndex>(session);
                    items = session.GetAllFrom(query).ToList();
                }

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    foreach (var item in items)
                    {
                        if (item.LetterTemplate is null)
                        {
                            numUnmatched++;
                            continue;
                        }
                        if (letterTemplates.TryGetValue(item.LetterTemplate, out var letterTemplate))
                        {
                            item.LetterTemplate = letterTemplate.ControlNumber;
                            numUpdated++;
                            session.Store(item);
                            continue;
                        }

                        var match = letterTemplates.Values.SingleOrDefault(x => new string(x.Name.ToLower().Where(char.IsLetterOrDigit).ToArray()) == new string((item.LetterTemplate ?? "").ToLower().Where(char.IsLetterOrDigit).ToArray()));
                        if (!(match is null))
                        {
                            item.LetterTemplate = match.ControlNumber;
                            numUpdated++;
                            session.Store(item);
                            continue;
                        }
                        numUnmatched++;
                    }

                    session.SaveChanges(GetType().Name);
                }
            }

            Console.WriteLine("Updated " + numUpdated + ".");
            Console.WriteLine("Unmatched " + numUnmatched + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}