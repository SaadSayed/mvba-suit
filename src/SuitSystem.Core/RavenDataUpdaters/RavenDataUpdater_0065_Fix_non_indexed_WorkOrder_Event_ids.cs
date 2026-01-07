using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
    [UsedImplicitly]
    public class RavenDataUpdater_0065_Fix_non_indexed_WorkOrder_Event_ids : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0065_Fix_non_indexed_WorkOrder_Event_ids(
            IRavenDbRepository ravenDbRepository,
            IRepository repository,
            IUnitOfWork unitOfWork)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/361
            Console.WriteLine(GetType().Name + " starts...");

            // we need to load and save every work order
            // so that the calculated field Event.Id gets stored
            // so that it becomes available in the WorkOrderSearchIndex.WorkOrderRow

            var numUpdated = 0;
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
                        session.Store(item);
                        numUpdated++;
                    }

                    session.SaveChanges(GetType().Name);
                }
            }

            Console.WriteLine("Updated " + numUpdated + ".");

            Console.WriteLine(GetType().Name + " ends...");
        }
    }
}