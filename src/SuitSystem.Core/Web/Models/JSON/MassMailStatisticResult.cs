using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class MassMailStatisticResult : IHaveAlert
    {
        public IList<MassMailStatisticDetail> JurisdictionDetails { get; set; }
        public IList<MassMailStatisticSummary> JurisdictionSummary { get; set; }
        public IList<MassMailStatisticSummary> SubjurisdictionSummary { get; set; }
        public IList<MassMailStatisticDetail> SubjurisdictionDetails { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}