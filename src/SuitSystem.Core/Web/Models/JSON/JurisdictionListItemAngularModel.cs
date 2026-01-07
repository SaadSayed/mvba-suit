namespace SuitSystem.Core.Web.Models.JSON
{

    [TypeGen.Core.TypeAnnotations.ExportTsInterface]
    public class JurisdictionListItemAngularModel : SelectableListItem
    {
        public string ContractSortName { get; set; }
        public string JurisdictionCode { get; set; }
        public bool Inactive { get; set; }
        public int DisplayOrderNumber { get; set; }
    }
}