using System.Collections.Generic;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class WorkOrderEventTotalModel
    {
        public string SubjurisdictionKey { get; set; }
        public string EnvelopeCount { get; set; }
        public string LetterCount { get; set; }
        public string PropertyCount { get; set; }
        public string TotalBaseTax { get; set; }
        public string TotalCalculatedTax { get; set; }
        public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
    }
}