using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0038_Migrate_RavenWorkOrder_Status : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0038_Migrate_RavenWorkOrder_Status(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public bool CanBeReRun => false;

		public void Update()
		{
			Console.WriteLine(GetType().Name + " starts...");

			List<RavenWorkOrder> workOrders;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				var query = session.Query<RavenWorkOrder, WorkOrdersByJurisdictionIndex>(); // any index that gets them all
				workOrders = session.GetAllFrom(query).ToList();
			}

            var numChanged = 0;

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var workOrder in workOrders)
				{
					if (!(workOrder.Events is null))
					{
						foreach (var @event in workOrder.Events.Where(x => !(x.MassMailReportOptions is null)))
						{
                            if (@event.Status == WorkOrderStatus.Processed.Key)
                            {
                                continue;
                            }
                            if (@event.EventTotals.Count == 0)
                            {
                                continue;
                            }

                            @event.Status = WorkOrderStatus.Processed.Key; // status was wrong
                            numChanged++;
                        }
					}

					session.Store(workOrder);
				}
				session.SaveChanges("correct status on work order events that have been processed");
			}

			Console.WriteLine(GetType().Name + " ends... corrected "+ numChanged+" work order event statuses");
		}
	}
}