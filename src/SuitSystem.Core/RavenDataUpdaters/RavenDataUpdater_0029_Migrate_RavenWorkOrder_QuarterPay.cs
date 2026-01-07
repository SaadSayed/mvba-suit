using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0029_Migrate_RavenWorkOrder_QuarterPay : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0029_Migrate_RavenWorkOrder_QuarterPay(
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

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var workOrder in workOrders)
				{
					workOrder.QuarterPayType = AccountsOrTaxRecords.Accounts.Key;
#pragma warning disable 618
					// workOrder.QuarterPay = IncludeExcludeOptions.GetFor(workOrder.IncludeQuarterPayAccounts).Key;
#pragma warning restore 618

					if (!(workOrder.Events is null))
					{
						foreach (var @event in workOrder.Events.Where(x => !(x.MassMailReportOptions is null)))
						{
							@event.MassMailReportOptions.QuarterPayType = AccountsOrTaxRecords.Accounts.Key;
#pragma warning disable 618
							// @event.MassMailReportOptions.QuarterPays = @event.MassMailReportOptions.QuarterPayAccounts is null ? IncludeExcludeOptions.Exclude.Key : IncludeExcludeOptions.GetFor(@event.MassMailReportOptions.QuarterPayAccounts).Key;
#pragma warning restore 618
						}
					}

					session.Store(workOrder);
				}
				session.SaveChanges("initialize quarter pay settings on work order events");
			}

			Console.WriteLine(GetType().Name + " ends...");
		}
	}
}