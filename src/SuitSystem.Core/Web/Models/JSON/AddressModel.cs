using System.Collections.Generic;

using SuitSystem.Core.Common;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class AddressModel : IHaveAlert, IHaveMessage
    {
        public string CareOf { get; set; }
        public string City { get; set; }
        public List<KeyValue> Countries { get; set; } = new List<KeyValue>();
        public KeyValue Country { get; set; } = new KeyValue();
        public string CountryName { get; set; }
        public string CountryType { get; set; }
        public string CountyName { get; set; }
        public string PostalCode { get; set; }
        public string State { get; set; }
        public KeyValue StateObj { get; set; }
        public List<KeyValue> States { get; set; } = new List<KeyValue>();
        public string Street { get; set; }
        public string ZipCode { get; set; }
        public string ZipPlus { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
    }
}