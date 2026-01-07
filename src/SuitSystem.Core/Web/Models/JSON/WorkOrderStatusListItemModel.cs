using System;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class WorkOrderStatusListItemModel
    {
        public string Jurisdiction { get; set; }
        public string ReportType { get; set; }
        public DateTime RequestDate { get; set; }
        public KeyValue OutputFile { get; set; }
        public bool OutputFileExists { get; set; }
        public string Status { get; set; }
        public string ErrorMessage { get; set; }
        public bool HasError { get; set; }
        public string WorkOrderId { get; set; }
    }
}