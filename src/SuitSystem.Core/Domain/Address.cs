using System;

using JetBrains.Annotations;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain.Mappings.Components;
using SuitSystem.Core.Xpertdoc;

namespace SuitSystem.Core.Domain
{
	public class Address : Component<Address>
	{
		[ComponentKey]
        [CanBeNull]
		[TrimmedValueMaxLength(AddressMap.CareOfMaxLength)]
		public virtual string CareOf { get; set; }

		[ComponentKey]
        [CanBeNull]
        [TrimmedValueMaxLength(AddressMap.CityMaxLength)]
		public virtual string City { get; set; }

		[ComponentKey]
        [CanBeNull]
        [TrimmedValueMaxLength(AddressMap.StateMaxLength)]
		public virtual State State { get; set; }

		[ComponentKey]
        [CanBeNull]
        [TrimmedValueMaxLength(AddressMap.StreetMaxLength)]
		public virtual string Street { get; set; }

		[ComponentKey]
        [CanBeNull]
        [TrimmedValueMaxLength(AddressMap.ZipCodeMaxLength)]
		[ValidationType(FieldValidationType.Digits)]
		public virtual string ZipCode { get; set; }

		[ComponentKey]
        [CanBeNull]
        [TrimmedValueMaxLength(AddressMap.ZipPlusMaxLength)]
		[ValidationType(FieldValidationType.Digits)]
		public virtual string ZipPlus { get; set; }

        [NotNull]
		public virtual string ToInlineAddress([CanBeNull] string separator = null)
		{
			if (separator is null)
			{
				separator = Environment.NewLine;
			}
			const bool isForeign = false;
			return TemplateAddressUtility.ToInlineAddress(CareOf, Street, City, ConvertToContactDetailState.Convert(State), Country.UnitedStates.Description, isForeign, null, ZipCode, ZipPlus, null, null, separator, true);
		}
	}

	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class AddressWithCounty : Address
	{
		[ComponentKey]
		public virtual string County { get; set; }
        public override string ToInlineAddress(string separator = null)
		{
			if (separator is null)
			{
				separator = Environment.NewLine;
			}
			const bool isForeign = false;
			return TemplateAddressUtility.ToInlineAddress(CareOf, Street, City, ConvertToContactDetailState.Convert(State), Country.UnitedStates.Description, isForeign, null, ZipCode, ZipPlus, null, null, separator, true);
		}
	}

	// ReSharper disable once ClassWithVirtualMembersNeverInherited.Global
	public class AddressWithCountryAndCounty : AddressWithCountry
	{
		[ComponentKey]
        [CanBeNull]
        public virtual string County { get; set; }

		public static bool Equals([CanBeNull] AddressWithCountryAndCounty address1, [CanBeNull] AddressWithCountryAndCounty address2)
		{
			if (address1 is null && address2 is null)
			{
				return true;
			}

            if (address1 is null || address2 is null)
            {
                return false;
            }

			if (address1.CareOf == address2.CareOf &&
			    address1.Street == address2.Street &&
			    address1.City == address2.City &&
			    address1.ZipCode == address2.ZipCode &&
			    address1.ZipPlus == address2.ZipPlus &&
			    address1.State.OrDefault().Key == address2.State.OrDefault().Key &&
			    address1.County == address2.County &&
			    address1.CountryType.OrDefault().Key == address2.CountryType.OrDefault().Key)
			{
				return true;
			}
			return false;
		}
        public override string ToInlineAddress(string separator = null)
		{
			if (separator is null)
			{
				separator = Environment.NewLine;
			}
			var isForeign = CountryType != Country.UnitedStates;
            // ReSharper disable once PossibleNullReferenceException
            var countryName = Country.UnitedStates.Description;
            return TemplateAddressUtility.ToInlineAddress(CareOf, Street, City, ConvertToContactDetailState.Convert(State), countryName, isForeign, null, isForeign ? PostalCode : ZipCode, ZipPlus, null, null, separator, true);
		}
	}	
	
	public class AddressWithCountry : Address
	{
		[ComponentKey]
        [CanBeNull]
        public virtual Country CountryType { get; set; }
        [CanBeNull]
        public virtual string CountryName { get; set; }
        [CanBeNull]
        public virtual string PostalCode { get; set; }
        public override string ToInlineAddress(string separator = null)
		{
			if (separator is null)
			{
				separator = Environment.NewLine;
			}
			var isForeign = CountryType != Country.UnitedStates;
            // ReSharper disable once PossibleNullReferenceException
            var countryName = Country.UnitedStates.Description;
            return TemplateAddressUtility.ToInlineAddress(CareOf, Street, City, ConvertToContactDetailState.Convert(State), countryName, isForeign, null, isForeign ? PostalCode : ZipCode, ZipPlus, null, null, separator, true);
		}
	}
}