using System;

using MvbaCore;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Dataload
{
	public class TaxRollAddressFieldMapper : NamedConstant<TaxRollAddressFieldMapper>, IAddressFieldMapper
	{
		public static readonly TaxRollAddressFieldMapper Street = new TaxRollAddressFieldMapper("TAX_ROLL_STREET", (r, k, address) => address.Street = r.MailingStreet.EmptyToNull(true));
		public static readonly TaxRollAddressFieldMapper City = new TaxRollAddressFieldMapper("TAX_ROLL_CITY", (r, k, address) => address.City = r.MailingCity.EmptyToNull(true));
		public static readonly TaxRollAddressFieldMapper State = new TaxRollAddressFieldMapper("TAX_ROLL_STATE", (r, k, address) => address.State = r.MailingState.EmptyToNull(true));
		public static readonly TaxRollAddressFieldMapper ZipCode = new TaxRollAddressFieldMapper("TAX_ROLL_ZIPCODE", (r, k, address) => address.ZipCode = r.MailingZipCode.EmptyToNull(true));
		public static readonly TaxRollAddressFieldMapper ZipPlus = new TaxRollAddressFieldMapper("TAX_ROLL_ZIPPLUS", (r, k, address) => address.ZipPlus = r.MailingZipPlus.EmptyToNull(true));
		public static readonly TaxRollAddressFieldMapper AddressType = new TaxRollAddressFieldMapper("TAX_ROLL_ADDRESS_TYPE", (r, k, address) =>
		{
			var addressType = Constants.AddressType.TaxOffice;
			address.AddressType = addressType.Key;
		});
		public static readonly TaxRollAddressFieldMapper EffectiveDate = new TaxRollAddressFieldMapper("TAX_ROLL_ADDR_ADD_DATE", (r, k, address) => address.EffectiveDate = r.TryParseDateTime(r.FileDate));
		public static readonly TaxRollAddressFieldMapper CareOf = new TaxRollAddressFieldMapper("TAX_ROLL_NAME_2", (r, k, address) => address.CareOf = r.Name2.EmptyToNull(true));
		public static readonly TaxRollAddressFieldMapper ReturnDate = new TaxRollAddressFieldMapper("TAX_ROLL_ADDR_RETURN_DATE", (r, k, address) => address.ReturnDate = r.ReturnIndicator == "Y" ? r.TryParseDateTime(r.FileDate) : null);
		public static readonly TaxRollAddressFieldMapper Name = new TaxRollAddressFieldMapper("TAX_ROLL_NAME_1", delegate { });

		private readonly Action<DataloadAccountTaxRecord, string, Address> _recordToMessageAddress;

		private TaxRollAddressFieldMapper(string key, Action<DataloadAccountTaxRecord, string, Address> recordToMessageAddress)
		{
			Add(key, this);
			_recordToMessageAddress = recordToMessageAddress;
		}

		public void Populate(DataloadAccountTaxRecord record, Address address)
		{
			_recordToMessageAddress(record, Key, address);
		}
	}
}