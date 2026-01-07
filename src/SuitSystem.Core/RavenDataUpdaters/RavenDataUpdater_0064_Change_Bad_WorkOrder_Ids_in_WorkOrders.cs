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
    public class RavenDataUpdater_0064_Change_Bad_WorkOrder_Ids_in_WorkOrders : IRavenDataUpdater
    {
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public RavenDataUpdater_0064_Change_Bad_WorkOrder_Ids_in_WorkOrders(
            IRavenDbRepository ravenDbRepository,
            IRepository repository,
            IUnitOfWork unitOfWork)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        public bool CanBeReRun => false;

        public void Update()
        {
            // https://github.com/mvbalaw/mvba-suit/issues/302
            Console.WriteLine(GetType().Name + " starts...");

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
                        if (item.Number.StartsWith("L"))
                        {
                            continue;
                        }

                        session.Delete<RavenWorkOrder>(item.Id);

                        var jurisdictionCode = item.JurisdictionCode;
                        var hashCode = item.Number.GetHashCode();
                        if (hashCode < 0)
                        {
                            hashCode = -hashCode;
                        }

                        var newNumber = jurisdictionCode + "_" + hashCode;

                        item.Number = newNumber;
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