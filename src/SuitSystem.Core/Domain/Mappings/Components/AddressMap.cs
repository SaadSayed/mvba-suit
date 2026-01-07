using FluentNHibernate.Mapping;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings.Components
{
	[UsedImplicitly]
	public class AddressMap : ComponentMap<Address>
	{
		public const int CareOfMaxLength = 255;
		public const int CityMaxLength = 255;
		public const int StateMaxLength = 255;
		public const int StreetMaxLength = 1000;
		public const int ZipCodeMaxLength = 5;
		public const int ZipPlusMaxLength = 4;

		public AddressMap()
		{
			Map(x => x.CareOf).Length(CareOfMaxLength);
			Map(x => x.Street).Length(StreetMaxLength);
			Map(x => x.City).Length(CityMaxLength);
			Map(x => x.State)
				.CustomType(typeof(NamedConstantUserType<State>));
			Map(x => x.ZipCode).Length(ZipCodeMaxLength);
			Map(x => x.ZipPlus).Length(ZipPlusMaxLength);
		}
	}

	[UsedImplicitly]
	public class AddressWithCountryMap : ComponentMap<AddressWithCountry>
	{
		public AddressWithCountryMap()
		{
			Map(x => x.CareOf);
			Map(x => x.Street).Length(1000);
			Map(x => x.City);
			Map(x => x.State)
				.CustomType(typeof(NamedConstantUserType<State>));
			Map(x => x.ZipCode);
			Map(x => x.ZipPlus);
			Map(x => x.CountryType)
				.CustomType(typeof(NamedConstantUserType<Country>));
			Map(x => x.CountryName);
			Map(x => x.PostalCode);
		}
	}

	[UsedImplicitly]
	public class AddressWithCountryAndCountyMap : ComponentMap<AddressWithCountryAndCounty>
	{
		public AddressWithCountryAndCountyMap()
		{
			Map(x => x.CareOf);
			Map(x => x.Street).Length(1000);
			Map(x => x.City);
			Map(x => x.State)
				.CustomType(typeof(NamedConstantUserType<State>));
			Map(x => x.ZipCode);
			Map(x => x.ZipPlus);
			Map(x => x.CountryType)
				.CustomType(typeof(NamedConstantUserType<Country>));
			Map(x => x.CountryName);
			Map(x => x.PostalCode);
			Map(x => x.County);
		}
	}

	[UsedImplicitly]
	public class AddressMapWithCounty : ComponentMap<AddressWithCounty>
	{
		public AddressMapWithCounty()
		{
			Map(x => x.CareOf);
			Map(x => x.Street).Length(1000);
			Map(x => x.County);
			Map(x => x.City);
			Map(x => x.State)
				.CustomType(typeof(NamedConstantUserType<State>));
			Map(x => x.ZipCode);
			Map(x => x.ZipPlus);
		}
	}
}