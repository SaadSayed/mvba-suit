using System;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
	public class SitusAddressFieldMapper : NamedConstant<SitusAddressFieldMapper>, IAddressFieldMapper
	{
		public static readonly SitusAddressFieldMapper Street = new SitusAddressFieldMapper("SITUS_STREET", (r, k, address) => address.Street = r.SitusStreet.EmptyToNull(true));
		public static readonly SitusAddressFieldMapper City = new SitusAddressFieldMapper("SITUS_CITY", (r, k, address) => address.City = r.SitusCity.EmptyToNull(true));
		public static readonly SitusAddressFieldMapper State = new SitusAddressFieldMapper("SITUS_STATE", (r, k, address) => address.State = r.SitusState.EmptyToNull(true));
		public static readonly SitusAddressFieldMapper ZipCode = new SitusAddressFieldMapper("SITUS_ZIPCODE", (r, k, address) => address.ZipCode = r.SitusZipCode.EmptyToNull(true));
		public static readonly SitusAddressFieldMapper ZipPlus = new SitusAddressFieldMapper("SITUS_ZIPPLUS", (r, k, address) => address.ZipPlus = r.SitusZipPlus.EmptyToNull(true));
		public static readonly SitusAddressFieldMapper AddressType = new SitusAddressFieldMapper("SITUS_ADDRESS_SOURCE", (r, k, address) =>
		{
			var addressType = Constants.AddressType.TaxOffice;
			address.AddressType = addressType?.Key;
		});
		private readonly Action<DataloadAccountTaxRecord, string, Address> _recordToMessageAddress;

		private SitusAddressFieldMapper(string key, Action<DataloadAccountTaxRecord, string, Address> recordToMessageAddress)
		{
			Add(key, this);
			_recordToMessageAddress = recordToMessageAddress;
		}

		public void Populate(DataloadAccountTaxRecord source, Address destination)
		{
			_recordToMessageAddress(source, Key, destination);
		}
	}
}