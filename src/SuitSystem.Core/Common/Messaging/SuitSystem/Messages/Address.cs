using System;
using System.Collections.Generic;
using System.Text;

using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Messaging.SuitSystem.Messages
{

    [Serializable]
	public class Address // used in dataload
	{
        [CanBeNull]
		public string AddressType { get; set; } // source
		public DateTime? AddressAddDate { get; set; } // source
		public string ChangedByLoginName { get; set; } // source, XOR vs ReturnedByLoginName
        [CanBeNull]
		public string CareOf { get; set; }
        [CanBeNull]
		public string City { get; set; }
		public DateTime? EffectiveDate { get; set; }
		public DateTime? ReturnDate { get; set; }
        [CanBeNull]
		public string ReturnType { get; set; }
        [CanBeNull]
		public string ReturnedByLoginName { get; set; }
        [CanBeNull]
		public string State { get; set; }
        [CanBeNull]
        public string Street { get; set; }
        [CanBeNull]
		public string ZipCode { get; set; }
        [CanBeNull]
		public string ZipPlus { get; set; }
		

		public bool IsValid => !(string.IsNullOrEmpty(Street) || string.IsNullOrEmpty(City) || string.IsNullOrEmpty(State));

		public override bool Equals(object obj)
		{
			if (obj is null)
			{
				return false;
			}

			return Equals(obj as Address);
		}

		public bool Equals([CanBeNull] Address other)
		{
			if (other is null) return false;
			if (ReferenceEquals(this, other)) return true;
			return string.Equals(CareOf, other.CareOf, StringComparison.CurrentCultureIgnoreCase) &&
			       string.Equals(City, other.City, StringComparison.CurrentCultureIgnoreCase) &&
			       string.Equals(State, other.State, StringComparison.CurrentCultureIgnoreCase) &&
			       string.Equals(Street, other.Street, StringComparison.CurrentCultureIgnoreCase) &&
			       string.Equals(ZipCode, other.ZipCode, StringComparison.CurrentCultureIgnoreCase) &&
			       string.Equals(ZipPlus, other.ZipPlus, StringComparison.CurrentCultureIgnoreCase);
// we don't use these to determine if the address changed:
//			string.Equals(AddressType, other.AddressType) && 
//			       (EffectiveDate is null && other.EffectiveDate is null || !(EffectiveDate is null) && !(other.EffectiveDate is null) && EffectiveDate.Value.ToString("d").Equals(other.EffectiveDate.Value.ToString("d"))) && 
//			       (ReturnDate is null && other.ReturnDate is null || !(ReturnDate is null) && !(other.ReturnDate is null) && ReturnDate.Value.ToString("d").Equals(other.ReturnDate.Value.ToString("d"))) && 
		}

		public override int GetHashCode()
		{
			return HashString.GetHashCode();
		}

		public int Hash => GetHashCode();

		public static IEnumerable<Tuple<string, string, string>> GetHashFieldValuesInOrder([CanBeNull] Address address)
		{
			var addressType = !(address is null) ? Common.Constants.AddressType.GetFor(address.AddressType) : null;
			yield return new Tuple<string, string, string>("AddressType", "AT", addressType is null ? "" : addressType.Key);
			yield return new Tuple<string, string, string>("CareOf", "CO", !(address?.CareOf is null) ? address.CareOf.ToUpper() : "");
			yield return new Tuple<string, string, string>("Street", "S", !(address?.Street is null) ? address.Street.ToUpper() : "");
			yield return new Tuple<string, string, string>("City", "C", !(address?.City is null) ? address.City.ToUpper() : "");
			yield return new Tuple<string, string, string>("State", "S", !(address?.State is null) ? address.State.ToUpper() : "");
			yield return new Tuple<string, string, string>("ZipCode", "ZC", !(address?.ZipCode is null) ? address.ZipCode.ToUpper() : "");
			yield return new Tuple<string, string, string>("ZipPlus", "ZP", !(address?.ZipPlus is null) ? address.ZipPlus.ToUpper() : "");
			// don't use these to check for changes
//			yield return new Tuple<string, string, string>("EffectiveDate", "ED", !(address is null) && !(address.EffectiveDate is null) ? address.EffectiveDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d") : "");
//			yield return new Tuple<string, string, string>("ReturnDate", "RD", !(address is null) && !(address.ReturnDate is null) ? address.ReturnDate.Value.ConvertToUTCDateTimeIfTimeZoneIsNotUTC().Date.ToString("d") : "");
		}

		private string HashString
		{
			get
			{
				var sb = new StringBuilder();
				foreach (var (_, item2, item3) in GetHashFieldValuesInOrder(this))
				{
					sb.AppendFormat("{0}:{1}\r\n", item2, item3);
				}
				return sb.ToString();
			}
		}

		public override string ToString()
		{
			if (!IsValid)
			{
				return "";
			}
			var sb = new StringBuilder();
			foreach (var field in GetHashFieldValuesInOrder(this))
			{
				sb.AppendLine(field.Item3);
			}
			return sb.ToString();
		}
	}
}