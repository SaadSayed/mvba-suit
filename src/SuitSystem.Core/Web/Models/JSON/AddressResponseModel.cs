namespace SuitSystem.Core.Web.Models.JSON
{
    public class AddressResponseModel : IHaveAlert
    {
        public string CareOf { get; set; }
        public string City { get; set; }
        public string SelectedCountry { get; set; }
        public string CountyName { get; set; }
        public string CountryName { get; set; }
        public string PostalCode { get; set; }
        public string SelectedState { get; set; }
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public string ZipPlus { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}