using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using AddressWithCounty = SuitSystem.Core.Domain.AddressWithCounty;
// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Xpertdoc.Extensions.Domain
{
	public static class AddressExtensions
	{
		public static string FormatUsingCommaSeparator([CanBeNull] this Address address, bool stateCodeInsteadOfStateName = false)
		{
			return FormatUsingSeparator(address, ", ", stateCodeInsteadOfStateName);
		}

		public static string FormatUsingSeparator([CanBeNull] this Address address, [NotNull] string separator, bool stateCodeInsteadOfStateName = false)
		{
			if (address is null)
			{
				return "";
			}
			return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), null, false, "", address.ZipCode, address.ZipPlus, "", "", separator, stateCodeInsteadOfStateName);
		}

		public static string FormatUsingSeparator([NotNull] this Common.Messaging.SuitSystem.Messages.Address address, [NotNull] string separator, bool stateCodeInsteadOfStateName = false)
        {
            return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State is null ? null : State.GetFor(address.State)), null, false, "", address.ZipCode, address.ZipPlus, "", "", separator, stateCodeInsteadOfStateName);
        }

		public static bool IsNullOrEmpty(this Address address)
		{
			if (address is null)
			{
				return true;
			}
			return address.Street.IsNullOrEmpty(true)
			       && address.City.IsNullOrEmpty(true)
			       && address.State is null
			       && address.ZipCode.IsNullOrEmpty(true)
			       && address.ZipPlus.IsNullOrEmpty(true);
		}

		public static string ToLetterAddress([NotNull] this Address address)
		{
			return TemplateAddressUtility.ToLetterAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), null, false, "", address.ZipCode, address.ZipPlus, "", "");
		}
	}
	
	public static class AddressWithCountryExtensions
	{
		public static string FormatUsingCommaSeparator([NotNull] this AddressWithCountry address)
		{
			return FormatUsingSeparator(address, ", ");
		}

		public static string FormatUsingSeparator([NotNull] this AddressWithCountry address, [NotNull] string separator)
		{
			var isForeign = address.CountryType != Country.UnitedStates;
			if (address.CountryType is null)
			{
				address.CountryType = Country.Unknown;
			}
			var countryName = isForeign ? address.CountryType == Country.Other || address.CountryType == Country.Unknown ? address.CountryName : address.CountryType.Description : null;
			return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), countryName, isForeign, "", isForeign ? address.PostalCode : address.ZipCode, isForeign ? "" : address.ZipPlus, "", "", separator);
		}

		public static bool IsNullOrEmpty(this AddressWithCountry address)
		{
			if (address is null)
			{
				return true;
			}
			return address.Street.IsNullOrEmpty(true)
			       && address.City.IsNullOrEmpty(true)
			       && address.State is null
			       && address.ZipCode.IsNullOrEmpty(true)
			       && address.ZipPlus.IsNullOrEmpty(true);
		}

		public static string ToLetterAddress(this AddressWithCountry address)
		{
			var isForeign = address.CountryType != Country.UnitedStates;
            // ReSharper disable once PossibleNullReferenceException
            var countryName = isForeign ? address.CountryType == Country.Other || address.CountryType == Country.Unknown ? address.CountryName : address.CountryType.Description : null;

			return TemplateAddressUtility.ToLetterAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), countryName, isForeign, "", isForeign ? address.PostalCode : address.ZipCode, address.ZipPlus, "", "");
		}
	}

	public static class AddressWithCountyExtensions
	{
		public static string FormatUsingCommaSeparator([NotNull] this AddressWithCounty address)
		{
			return FormatUsingSeparator(address, ", ");
		}

		public static string FormatUsingSeparator([NotNull] this AddressWithCounty address, string separator)
		{
			return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), null, false, address.County, address.ZipCode, address.ZipPlus, "", "", separator);
		}

		public static bool IsNullOrEmpty(this AddressWithCounty address)
		{
			if (address is null)
			{
				return true;
			}
			return address.Street.IsNullOrEmpty(true)
			       && address.City.IsNullOrEmpty(true)
			       && address.County.IsNullOrEmpty(true)
			       && address.State is null
			       && address.ZipCode.IsNullOrEmpty(true)
			       && address.ZipPlus.IsNullOrEmpty(true);
		}

		public static string ToLetterAddress(this AddressWithCounty address)
		{
			return TemplateAddressUtility.ToLetterAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), null, false, address.County, address.ZipCode, address.ZipPlus, "", "");
		}
	}

	public static class AddressWithCountryAndCountyExtensions
	{
		public static string FormatUsingCommaSeparator([NotNull] this RavenAddressWithCountryAndCounty address)
		{
			return FormatUsingSeparator(address, ", ");
		}
		public static string FormatUsingCommaSeparator([NotNull] this AddressWithCountryAndCounty address)
		{
			return FormatUsingSeparator(address, ", ");
		}

		public static string FormatUsingSeparator([NotNull] this RavenAddressWithCountryAndCounty address, string separator)
		{
			var isForeign = address.CountryType != Country.UnitedStates;
			if (address.CountryType is null)
			{
				address.CountryType = Country.Unknown;
			}
			var countryName = isForeign ? address.CountryType == Country.Other || address.CountryType == Country.Unknown ? address.CountryName : address.CountryType.Description : null;
			return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), countryName, isForeign, address.County, isForeign ? address.PostalCode : address.ZipCode, address.ZipPlus, "", "", separator);
		}

		public static string FormatUsingSeparator([NotNull] this AddressWithCountryAndCounty address, string separator)
		{
			var isForeign = address.CountryType != Country.UnitedStates;
			if (address.CountryType is null)
			{
				address.CountryType = Country.Unknown;
			}
			var countryName = isForeign ? address.CountryType == Country.Other || address.CountryType == Country.Unknown ? address.CountryName : address.CountryType.Description : null;
			return TemplateAddressUtility.ToInlineAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), countryName, isForeign, address.County, isForeign ? address.PostalCode : address.ZipCode, address.ZipPlus, "", "", separator);
		}

		public static bool IsNullOrEmpty(this AddressWithCountryAndCounty address)
		{
			if (address is null)
			{
				return true;
			}
			return address.Street.IsNullOrEmpty(true)
			       && address.City.IsNullOrEmpty(true)
			       && address.County.IsNullOrEmpty(true)
			       && address.State is null
			       && address.ZipCode.IsNullOrEmpty(true)
			       && address.ZipPlus.IsNullOrEmpty(true);
		}

		public static string ToLetterAddress(this AddressWithCountryAndCounty address)
		{
			var isForeign = address.CountryType != Country.UnitedStates;
            // ReSharper disable once PossibleNullReferenceException
            var countryName = isForeign ? address.CountryType == Country.Other || address.CountryType == Country.Unknown ? address.CountryName : address.CountryType.Description : null;
			return TemplateAddressUtility.ToLetterAddress(address.CareOf, address.Street, address.City, ConvertToContactDetailState.Convert(address.State), countryName, isForeign, address.County, isForeign ? address.PostalCode : address.ZipCode, address.ZipPlus, "", "");
		}
	}
}