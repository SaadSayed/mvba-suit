using System;
using System.Diagnostics.CodeAnalysis;

using JetBrains.Annotations;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Common.Xpertdoc.Model
{
	[Serializable]
	public class ContactDetails
	{
        [CanBeNull]
        public string CareOf { get; set; }
        [CanBeNull]
        public string City { get; set; }
        [CanBeNull]
        public string County { get; set; }
        [CanBeNull]
        public string FaxNumber { get; set; }
        [CanBeNull]
        public string PhoneNumber { get; set; }
        [CanBeNull]
        public ContactDetailsState State { get; set; } = new ContactDetailsState();
        [CanBeNull]
        public string Street { get; set; }
        [CanBeNull]
        public string ZipCode { get; set; }
        [CanBeNull]
        public string ZipPlus { get; set; }
        [CanBeNull]
        public string CountryName { get; set; }
        [CanBeNull]
        public string PostalCode { get; set; }
		public bool IsForeign { get; set; }

		public override bool Equals(object obj)
		{
            if (!(obj is ContactDetails other))
			{
				return false;
			}

			return Equals(other);
		}

		public bool Equals(ContactDetails other)
		{
			return string.Equals(CareOf, other.CareOf) && 
			       string.Equals(City, other.City) && 
			       string.Equals(County, other.County) && 
			       string.Equals(FaxNumber.EmptyToNull(true), other.FaxNumber.EmptyToNull(true)) && 
			       string.Equals(PhoneNumber.EmptyToNull(true), other.PhoneNumber.EmptyToNull(true)) && 
			       Equals(State, other.State) && 
			       string.Equals(Street, other.Street) && 
			       string.Equals(ZipCode, other.ZipCode) && 
			       string.Equals(ZipPlus, other.ZipPlus) && 
			       string.Equals(CountryName, other.CountryName) && 
			       string.Equals(PostalCode, other.PostalCode) && 
			       IsForeign == other.IsForeign;
		}

		[SuppressMessage("ReSharper", "NonReadonlyMemberInGetHashCode")]
        public override int GetHashCode()
		{
			unchecked
			{
				var hashCode = !(CareOf is null) ? CareOf.GetHashCode() : 0;
				hashCode = (hashCode * 397) ^ (!(City is null) ? City.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(County is null) ? County.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(FaxNumber is null) ? FaxNumber.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(PhoneNumber is null) ? PhoneNumber.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(State is null) ? State.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(Street is null) ? Street.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(ZipCode is null) ? ZipCode.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(ZipPlus is null) ? ZipPlus.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(CountryName is null) ? CountryName.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ (!(PostalCode is null) ? PostalCode.GetHashCode() : 0);
				hashCode = (hashCode * 397) ^ IsForeign.GetHashCode();
				return hashCode;
			}
		}
	}
}