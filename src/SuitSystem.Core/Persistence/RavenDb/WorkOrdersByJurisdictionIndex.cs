using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class WorkOrdersByJurisdictionIndex : AbstractIndexCreationTask<RavenWorkOrder, WorkOrderByJurisdictionRow>
	{
		public WorkOrdersByJurisdictionIndex()
		{
			Map = workOrders =>
				from workOrder in workOrders
				select new WorkOrderByJurisdictionRow
				{
					JurisdictionCode = workOrder.JurisdictionCode
				};

			StoreAllFields(FieldStorage.Yes);
			Index(x => x.JurisdictionCode, FieldIndexing.Exact);
		}
	}

	public class WorkOrderByJurisdictionRow
	{
		public string JurisdictionCode { get; set; }
	}
}