using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Xpertdoc;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    [Serializable]
	public class RavenUsAddress
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string CareOf { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string City { get; set; }
		public State State { get; set; }
		public string Street { get; set; }
		public string ZipCode { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string ZipPlus { get; set; }

		public virtual string ToInlineAddress(string separator= null)
        {
            if (!IsValid())
            {
                return "";
            }

            if (separator is null)
            {
                separator = Environment.NewLine;
            }
			return TemplateAddressUtility.ToInlineAddress(CareOf, Street, City, ConvertToContactDetailState.Convert(State), Country.UnitedStates.Description, false, null, ZipCode, ZipPlus, null, null, separator, true);
		}

		public virtual bool IsValid()
		{
			return !string.IsNullOrEmpty(Street) && !string.IsNullOrEmpty(City);
		}

        public bool CanPrintLabel()
        {
            if (string.IsNullOrEmpty(Street) || Street.Trim().Length == 0)
            {
                return false;
            }
            if (string.IsNullOrEmpty(City) || City.Trim().Length == 0)
            {
                return false;
            }
            if (State is null)
            {
                return false;
            }
            if (string.IsNullOrEmpty(ZipCode) || ZipCode.Trim().Length == 0)
            {
                return false;
            }

            return true;
        }
    }

	public class RavenAddressWithCountry : RavenUsAddress
	{
        [CanBeNull]
		public Country CountryType { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string CountryName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string PostalCode { get; set; }
		public override string ToInlineAddress(string separator=null)
		{
			if (!IsValid())
			{
				return "";
			}

			if (separator is null)
			{
				separator = Environment.NewLine;
			}
			var isForeign = CountryType != Country.UnitedStates;
            return TemplateAddressUtility.ToInlineAddress(CareOf, Street, City, ConvertToContactDetailState.Convert(State), Country.UnitedStates.Description, isForeign, null, isForeign ? PostalCode : ZipCode, ZipPlus, null, null, separator, true);
		}
		public override bool IsValid()
		{
            if (CountryType?.CountryCode is null)
			{
				return false;
			}


			if (CountryType.CountryCode == Country.Unknown.CountryCode)
			{
				return false;
			}

			return base.IsValid();
		}
	}

	public class RavenAddressWithCountryAndCounty : RavenAddressWithCountry
	{
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string County { get; set; }
		public override string ToInlineAddress(string separator = null)
		{
			if (!IsValid())
			{
				return "";
            }

            if (separator is null)
            {
                separator = Environment.NewLine;
            }

            var isForeign = CountryType != Country.UnitedStates;
			return TemplateAddressUtility.ToInlineAddress(CareOf, Street, City, ConvertToContactDetailState.Convert(State), Country.UnitedStates.Description, isForeign, County, isForeign ? PostalCode : ZipCode, ZipPlus, null, null, separator, true);
		}
	}
}