using System;

using MvbaCore;

using SuitSystem.Core.Common.Constants;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class PaymentAddressType : NamedConstant<PaymentAddressType>
	{
		public static readonly PaymentAddressType AlternateJurisdictionAddress = new PaymentAddressType("alternatejurisdictionaddress", "Mass Mail Alternate Jurisdiction Address", x => x.AlternateAddress ?? x.MailingAddress);
		public static readonly PaymentAddressType BankruptcyReturnAddress = new PaymentAddressType("bankruptcyreturnaddress", "Bankruptcy Return Address", x => x.BankruptcyReturnAddress ?? x.MailingAddress);
		public static readonly PaymentAddressType BranchOfficeAddress = new PaymentAddressType("branchofficeaddress", "Branch Office Address", x => x.BranchOffice?.MailingAddress ?? x.MailingAddress);
		public static readonly PaymentAddressType FieldOfficeAddress = new PaymentAddressType("fieldofficeaddress", "Field Office Address", x => x.FieldOffice?.MailingAddress ?? x.MailingAddress);
		[DefaultKey]
		public static readonly PaymentAddressType JurisdictionAddress = new PaymentAddressType("jurisdictionaddress", "Jurisdiction Address", x => x.MailingAddress);
		public static readonly PaymentAddressType MainOfficeAddress = new PaymentAddressType("mainofficeaddress", "Main Office Address", x => new Address
			                                                                                                                                      {
				                                                                                                                                      Street = SystemDefaults.CompanyMailingAddressStreet,
				                                                                                                                                      City = SystemDefaults.CompanyMailingAddressCity,
				                                                                                                                                      State = State.GetFor(SystemDefaults.DefaultStateCode),
				                                                                                                                                      ZipCode = SystemDefaults.CompanyMailingAddressZipCode.Split('-')[0],
				                                                                                                                                      ZipPlus = SystemDefaults.CompanyMailingAddressZipCode.Split('-')[1]
			                                                                                                                                      });

		private PaymentAddressType(string key, string description, Func<Jurisdiction, Address> getPaymentAddress)
		{
			Description = description;
			GetPaymentAddress = getPaymentAddress;
			Add(key, this);
		}

		public string Description { get; }
		public Func<Jurisdiction, Address> GetPaymentAddress { get; }
	}
}