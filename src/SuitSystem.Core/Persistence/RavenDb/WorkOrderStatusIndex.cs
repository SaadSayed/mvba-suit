using System;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class WorkOrderStatusIndex : AbstractIndexCreationTask<RavenWorkOrder, WorkOrderStatusRow>
	{
		public WorkOrderStatusIndex()
		{

			Map = workOrders =>
				from workOrder in workOrders
				from workOrderEvent in workOrder.Events
				let reportType = workOrderEvent.ReportType
				where  reportType != null // *** do not replace != with is check here
				select new WorkOrderStatusRow
				{
					WorkOrderId = workOrder.Id,
					JurisdictionCode = workOrder.JurisdictionCode,
					Status = workOrderEvent.Status,
					ErrorMessage = workOrderEvent.ErrorMessage,
					OutputFile = workOrderEvent.AccountsFilePath,
					ReportType = workOrderEvent.ReportType,
					RequestDate = workOrderEvent.TransactionDate,
					WorkOrderStatusInfo = workOrderEvent.Status + " " + workOrderEvent.ErrorMessage + " " + workOrderEvent.AccountsFilePath + " " + workOrderEvent.ReportType + " " + workOrderEvent.TransactionDate.ToShortDateString() 
				};

			StoreAllFields(FieldStorage.Yes);
			Index(x => x.ReportType, FieldIndexing.Search);
			Index(x => x.WorkOrderStatusInfo, FieldIndexing.Search);
			Index(x => x.JurisdictionCode, FieldIndexing.Exact);
		}
	}

	public class WorkOrderStatusRow
	{
        private DateTime _requestDate;
        public string JurisdictionCode { get; set; }
        public DateTime RequestDate
        {
            get => _requestDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _requestDate = value;
        }
        public string ReportType { get; set; }
		public string OutputFile { get; set; }
		public string Status { get; set; }
		public string ErrorMessage { get; set; }
		public string WorkOrderStatusInfo { get; set; }
		public string WorkOrderId { get; set; }
	}
}