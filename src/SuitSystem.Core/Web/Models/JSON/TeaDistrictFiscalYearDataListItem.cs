namespace SuitSystem.Core.Web.Models.JSON
{

    public class TeaDistrictFiscalYearDataListItem : SelectableListItem
    {
        public string SchoolDistrictName { get; set; }
        public string SchoolDistrictNumber { get; set; }
        public int Year { get; set; }
        public string CountyName { get; set; }
    }
}