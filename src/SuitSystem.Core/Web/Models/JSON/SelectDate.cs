namespace SuitSystem.Core.Web.Models.JSON
{

    public class SelectDate : SelectDateResponse
    {
        public DropDownListModel Day { get; set; }
        public DropDownListModel Month { get; set; }
    }
}