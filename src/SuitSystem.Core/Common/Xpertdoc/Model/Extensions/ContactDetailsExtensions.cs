using System;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Xpertdoc.Model.Extensions
{
	public static class ContactDetailsExtensions
	{
        [NotNull]
		public static string FormatUsingNewlineSeparator([CanBeNull] this ContactDetails contactDetails, bool stateCodeInsteadOfStateName = false)
		{
            if (contactDetails is null)
            {
                return "";
            }
            return TemplateAddressUtility.ToInlineAddress(contactDetails.CareOf, contactDetails.Street, contactDetails.City, contactDetails.State, contactDetails.CountryName, contactDetails.IsForeign, contactDetails.County, contactDetails.IsForeign ? contactDetails.PostalCode : contactDetails.ZipCode, contactDetails.ZipPlus, contactDetails.PhoneNumber, contactDetails.FaxNumber, Environment.NewLine, stateCodeInsteadOfStateName);
		}

        [NotNull]
		public static string FormatUsingSeparator([CanBeNull] this ContactDetails contactDetails, string separator, bool stateCodeInsteadOfStateName = false)
		{
            if (contactDetails is null)
            {
                return "";
            }
            return TemplateAddressUtility.ToInlineAddress(contactDetails.CareOf, contactDetails.Street, contactDetails.City, contactDetails.State, contactDetails.CountryName, contactDetails.IsForeign, contactDetails.County, contactDetails.IsForeign ? contactDetails.PostalCode : contactDetails.ZipCode, contactDetails.ZipPlus, contactDetails.PhoneNumber, contactDetails.FaxNumber, separator, stateCodeInsteadOfStateName);
		}

        [NotNull]
		public static string ToLetterAddress([CanBeNull] this ContactDetails contactDetails, bool stateCodeInsteadOfStateName = false)
		{
            if (contactDetails is null)
            {
                return "";
            }
			return TemplateAddressUtility.ToLetterAddress(contactDetails.CareOf, contactDetails.Street, contactDetails.City, contactDetails.State, contactDetails.CountryName, contactDetails.IsForeign, contactDetails.County, contactDetails.IsForeign ? contactDetails.PostalCode : contactDetails.ZipCode, contactDetails.ZipPlus, contactDetails.PhoneNumber, contactDetails.FaxNumber, stateCodeInsteadOfStateName);
		}

        [NotNull]
		public static string ToMailingAddress([CanBeNull] this ContactDetails contactDetails, bool stateCodeInsteadOfStateName = false)
		{
            if (contactDetails is null)
            {
                return "";
            }
            return TemplateAddressUtility.ToLetterAddress(contactDetails.CareOf, contactDetails.Street, contactDetails.City, contactDetails.State, contactDetails.CountryName, contactDetails.IsForeign, null, contactDetails.IsForeign ? contactDetails.PostalCode : contactDetails.ZipCode, contactDetails.ZipPlus, contactDetails.PhoneNumber, contactDetails.FaxNumber, stateCodeInsteadOfStateName);
		}
	}
}