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
	public class RavenDataUpdater_0003MigrateWorkorders_UpdateStatus : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0003MigrateWorkorders_UpdateStatus(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");
			List<RavenWorkOrder> list;
			using (var session = _ravenDbRepository.OpenSessionForQuery)
			{
				RavenDbRepository.WaitForNonStaleIndexes();
				var query = _ravenDbRepository.Query<RavenWorkOrder, WorkOrderStatusIndex>(session);
				list = session.GetAllFrom(query).ToList();
			}

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				var updated = new HashSet<string>();

				foreach (var workOrder in list)
				{
                    if (!(workOrder.Events is null))
					{
						foreach (var @event in workOrder.Events)
						{
							// has non-null accounts file path
							if (!string.IsNullOrEmpty(@event.AccountsFilePath))
							{
								if (@event.Status != WorkOrderStatus.Processed.Description && @event.Status != WorkOrderStatus.Processed.Key)
								{
									@event.Status = WorkOrderStatus.Processed.Description;
									updated.Add(workOrder.Id);
									continue;
								}
							}

							// has any event totals
							if (@event.EventTotals.Any())
							{
								if (@event.Status != WorkOrderStatus.Processed.Description && @event.Status != WorkOrderStatus.Processed.Key)
								{
									@event.Status = WorkOrderStatus.Processed.Description;
									updated.Add(workOrder.Id);
								}
							}
						}
					}

					if (updated.Contains(workOrder.Id))
					{
						session.Store(workOrder);
					}
				}


				Console.WriteLine("Number of workorders updated: " + updated.Count);

				session.SaveChanges("update workorders in "+nameof(RavenDataUpdater_0003MigrateWorkorders_UpdateStatus));
			}

			Console.WriteLine("Migration ends...");
		}
		public bool CanBeReRun => false;
	}
}