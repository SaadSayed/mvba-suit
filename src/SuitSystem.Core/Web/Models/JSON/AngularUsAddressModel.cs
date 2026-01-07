namespace SuitSystem.Core.Web.Models.JSON
{
    public class AngularUsAddressModel : IHaveAlert
    {
        public string CareOf { get; set; }
        public string City { get; set; }
        public SemanticDropDownListModel Country { get; set; } = new SemanticDropDownListModel();
        public string CountryName { get; set; }
        public string CountryType { get; set; }
        public string CountyName { get; set; }
        public string PostalCode { get; set; }
        public SemanticDropDownListModel State { get; set; } = new SemanticDropDownListModel();
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public string ZipPlus { get; set; }
        public string DeliveryPoint { get; set; }
        public string CheckDigit { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
    }
}