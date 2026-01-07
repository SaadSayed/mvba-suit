using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class AddressWrapper
	{
		private readonly string _accumailedStreetId;
		private readonly string _prefix;
		private readonly bool _titleCase;

		public AddressWrapper(string prefix, string accumailedStreetId, bool titleCase = false)
		{
			_prefix = prefix;
			_accumailedStreetId = accumailedStreetId;
			_titleCase = titleCase;
		}

		public static IAmGenericInputThatCanBeChanged AddMailingAddress(IBrowserContext z)
		{
			return z.InputWithLabel("Add Mailing Address (If different from Service Address)");
		}

		public IAmGenericInputThatCanBeChanged AccumailedStreet(IBrowserContext z)
		{
			return z.InputWithId(_accumailedStreetId);
		}

		public IAmGenericInputThatCanBeChanged CareOf(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "CareOf" : "careOf"));
		}

		public IAmGenericInputThatCanBeChanged City(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "City" : "city"));
		}
		
		public IAmGenericInputThatCanBeChanged AccumailedCity(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + "accumailed_city");
		}

		public INavigationControl ClearButton(IBrowserContext z)
		{
			return z.NavigationControlWithId(_prefix + "_" + "clear");
		}

		public INavigationControl ClearButton2(IBrowserContext z)
		{
			return z.NavigationControlWithId(_prefix + "_" + "clear2");
		}

		public IAmGenericInputThatCanBeChanged CountryName(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "CountryName" : "countryName"));
		}

		public DropDownListWrapper CountryType(IBrowserContext z)
		{
			return z.DropDownListWithId(_prefix + "_" + (_titleCase ? "CountryType" : "countryType"));
		}

		public IAmGenericInputThatCanBeChanged CountyName(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "CountyName" : "countyName"));
		}
		
		public IAmGenericInputThatCanBeChanged AccumailedCountyName(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "AccumailedCountyName" : "accumailedCountyName"));
		}

		public IAmGenericInputThatCanBeChanged PostalCode(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "PostalCode" : "postalCode"));
		}

		public DropDownListWrapper State(IBrowserContext z)
		{
			return z.DropDownListWithId(_prefix + "_" + (_titleCase ? "State" : "state"));
		}

		public IAmGenericInputThatCanBeChanged Street(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "Street" : "street"));
		}

		public IAmGenericInputThatCanBeChanged ZipCode(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "ZipCode" : "zipCode"));
		}

		public IAmGenericInputThatCanBeChanged ZipPlus(IBrowserContext z)
		{
			return z.InputWithId(_prefix + "_" + (_titleCase ? "ZipPlus" : "zipPlus"));
		}

		public static class Controls
		{
			public static AddressWrapper SitusAddressPrefix => new AddressWrapper("situsAddress", "situsAddress_accumailed_street", titleCase:false);
			public static AddressWrapper AttorneyAddressPrefix => new AddressWrapper("attorney_Address", "attorney_AddressStreeAccumail", titleCase: true);
			public static AddressWrapper AddressPrefix => new AddressWrapper("address", "addressStreetAccumail", titleCase: true);
			public static AddressWrapper Address2Prefix => new AddressWrapper("address", "accumailed_street", titleCase: false);

			public static AddressWrapper MailingAddressPrefix => new AddressWrapper("mailingAddress", "mailingAddress_accumailed_street");

			public static AddressWrapper ServiceAddressPrefix => new AddressWrapper("serviceAddress", "serviceAddress_accumailed_street");
			public static AddressWrapper PurchaserAddressPrefix => new AddressWrapper("purchaserAddress", "purchaserAddressStreetAccumail", true);
			public static AddressWrapper AttorneyPrefix => new AddressWrapper("attorney", "attorney_accumailed_street");
			public static AddressWrapper ExternalAttorneyAddressPrefix => new AddressWrapper("externalAttorney_Address", "externalAttorneyStreetAccumail", true);
			public static AddressWrapper TrusteeAddressPrefix => new AddressWrapper("trustee_Address", "trustee_AddressStreetAccumail", titleCase: true);
			public static AddressWrapper Debtor1AddressPrefix => new AddressWrapper("debtor1Address", "debtor1AddressStreetAccumail", titleCase:true);
			public static AddressWrapper Debtor2AddressPrefix => new AddressWrapper("debtor2Address", "debtor2AddressStreetAccumail", titleCase: true);

			public static class Generic
			{
				public static IAmGenericInputThatCanBeChanged AccumailedStreet(IBrowserContext z)
				{
					return z.InputWithId("accumailed_street");
				}

				public static IAmGenericInputThatCanBeChanged CareOf(IBrowserContext z)
				{
					return z.InputWithLabel("Care of:");
				}

				public static IAmGenericInputThatCanBeChanged City(IBrowserContext z)
				{
					return z.InputWithLabel("City:");
				}
				public static IAmGenericInputThatCanBeChanged AccumailedCity(IBrowserContext z)
				{
					return z.InputWithId("accumailed_city");
				}

				public static IAmGenericInputThatCanBeChanged CountryName(IBrowserContext z)
				{
					return z.InputWithId("countryName");
				}

				public static DropDownListWrapper CountryType(IBrowserContext z)
				{
					return z.DropDownListWithId("countryType");
				}

				public static IAmGenericInputThatCanBeChanged CountyName(IBrowserContext z)
				{
					return z.InputWithId("countyName");
				}
		
				public static IAmGenericInputThatCanBeChanged AccumailedCountyName(IBrowserContext z)
				{
					return z.InputWithId("accumailedCountyName");
				}

				public static IAmGenericInputThatCanBeChanged PostalCode(IBrowserContext z)
				{
					return z.InputWithId("postalCode");
				}

				public static DropDownListAndLabelWrapper State(IBrowserContext z)
				{
					return new DropDownListAndLabelWrapper(z, "State:");
				}

				public static IAmGenericInputThatCanBeChanged Street(IBrowserContext z)
				{
					return z.InputWithLabel("Street:");
				}

				public static TextBoxAndLabelWrapper ZipCode(IBrowserContext z)
				{
					return new TextBoxAndLabelWrapper(z, "Zip:");
				}

				public static IAmGenericInputThatCanBeChanged ZipPlus(IBrowserContext z)
				{
					return z.InputWithId("zipPlus");
				}

				public static IAmGenericInputThatCanBeChanged ReactZipPlus(IBrowserContext z)
				{
					return z.InputWithId("Address_zipPlus");
				}
			}
		}
	}
}