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
    public class RavenDataUpdater_0063_Fix_LetterTemplate_Ids_that_contain_a_space : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0063_Fix_LetterTemplate_Ids_that_contain_a_space(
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
            // https://github.com/mvbalaw/mvba-suit/issues/212
            Console.WriteLine(GetType().Name + " starts...");

            var numLetterTemplatesUpdated = 0;
            var numWorkOrdersUpdated = 0;
            {

                var letterTemplates = _mediator.GetAllLetterTemplates()
                    .Where(x=>x.Id.Contains(' '))
                    .ToList();

                IList<RavenWorkOrder> workOrders;
                using (var session = _ravenDbRepository.OpenSessionForQuery)
                {
                    var query = _ravenDbRepository.Query<RavenWorkOrder, WorkOrdersByJurisdictionIndex>(session);
                    workOrders = session.GetAllFrom(query).ToList();
                }

                using (var session = _ravenDbRepository.OpenSessionForUpdate)
                {
                    foreach (var letterTemplate in letterTemplates)
                    {
                        var matchingWorkOrders = workOrders.Where(x => x.LetterTemplate == letterTemplate.ControlNumber).ToList();

                        session.Delete<RavenLetterTemplate>(letterTemplate.Id);
                        letterTemplate.ControlNumber = new string((letterTemplate.Name).ToLower().Where(char.IsLetterOrDigit).ToArray());

                        numLetterTemplatesUpdated++;
                        session.Store(letterTemplate);

                        foreach (var workOrder in matchingWorkOrders)
                        {
                            workOrder.LetterTemplate = letterTemplate.ControlNumber;

                            numWorkOrdersUpdated++;
                            session.Store(workOrder);
                        }
                    }

                    session.SaveChanges(GetType().Name);
                }
            }

            Console.WriteLine("Updated " + numLetterTemplatesUpdated + " letter templates and "+numWorkOrdersUpdated+" work orders.");

            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}