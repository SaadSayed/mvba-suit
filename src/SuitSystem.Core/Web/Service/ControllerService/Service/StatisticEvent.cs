using System;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Service.ControllerService.Service
{
    public class StatisticEvent
    {
        public string JurisdictionCode => WorkOrder.JurisdictionCode;
        public RavenWorkOrder WorkOrder { get; set; }
        public WorkOrderEvent Event { get; set; }
        public WorkOrderEventTotal EventTotal { get; set; }
        public string SubjurisdictionCode => EventTotal.SubjurisdictionCode;
        public DateTime TransactionDate => Event.TransactionDate;
    }
}