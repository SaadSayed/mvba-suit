using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class SuitCaseDefendantListing
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ServiceAddress { get; set; }
        public List<SuitCaseDefendantCitationListing> Citations { get; set; } = new List<SuitCaseDefendantCitationListing>();
        public string ServiceType { get; set; }
    }
}