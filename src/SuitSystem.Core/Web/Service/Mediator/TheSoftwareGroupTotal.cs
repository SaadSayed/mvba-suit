using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Service.Mediator
{

    public class TheSoftwareGroupTotal
    {
        public string Label { get; set; }
        public decimal MO { get; set; }
        public string MOStr => MO.FormatAsDollarValue();
        public decimal IS { get; set; }
        public string ISStr => IS.FormatAsDollarValue();
        public decimal Total { get; set; }
        public string TotalStr => Total.FormatAsDollarValue();
        public bool IsRecordCount { get; set; }
        public bool IsTotal { get; set; }
    }
}