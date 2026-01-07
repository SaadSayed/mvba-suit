namespace SuitSystem.Core.Web.Models.JSON
{
    public class AddressRequestModel
    {
        public string CareOf { get; set; }
        public string City { get; set; }
        public DropDownListRequestModelHavingSelectedValueWithKey Country { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
        public string CountryName { get; set; }
        public string CountryType { get; set; }
        public string CountyName { get; set; }
        public string PostalCode { get; set; }
        public DropDownListRequestModelHavingSelectedValueWithKey State { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public string ZipPlus { get; set; }
    }
}