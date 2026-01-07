using System;

using JetBrains.Annotations;

using TexasCourtFiling.Domain.eFileTexas;

namespace SuitSystem.Core.Service.eFileTexas.Model
{
    [Serializable]
    public class Address : IAddress
    {
        public string Street2 { get; set; }
        public string City { get; set; }
        public string StateCode { get; set; }
        public string Street { get; set; }
        public string PostalCode { get; set; }
        [CanBeNull]
        public string ZipPlus { get; set; }
        [CanBeNull]
        public string CountryCode { get; set; }
    }
}