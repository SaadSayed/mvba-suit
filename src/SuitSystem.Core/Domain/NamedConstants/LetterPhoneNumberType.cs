using System;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class LetterPhoneNumberType : NamedConstant<LetterPhoneNumberType>
	{
		[DefaultKey]
		public static readonly LetterPhoneNumberType Jurisdiction = new LetterPhoneNumberType("jurisdiction", "Jurisdiction", 1, j => j.Phone?.IsValid() == true ? j.Phone.ToString() : null, j=>j.Phone?.IsValid() == true ? j.Phone : null);
		public static readonly LetterPhoneNumberType Alternate = new LetterPhoneNumberType("alternate", "Alternate", 2, j => !j.AlternatePhoneNumber.IsNullOrEmpty(true) ? j.AlternatePhoneNumber : null, j =>
        {
            if (j.AlternatePhoneNumber.IsNullOrEmpty(true))
            {
                return null;
            }

            return new Phone { Number = j.AlternatePhoneNumber}; // don't try to convert, could contain 2 phone number
        });

		private LetterPhoneNumberType(string key, string description, int displayOrderNumber, Func<Jurisdiction,string> getPhoneNumberIfValid, Func<Jurisdiction, Phone> getPhoneIfValid)
		{
			Description = description;
            DisplayOrderNumber = displayOrderNumber;
            GetPhoneNumberIfValid = getPhoneNumberIfValid;
            GetPhoneIfValid = getPhoneIfValid;
			Add(key, this);
		}

		public string Description { get; }
        public int DisplayOrderNumber { get; }
        public Func<Jurisdiction, string> GetPhoneNumberIfValid { get; }
        public Func<Jurisdiction, Phone> GetPhoneIfValid { get; }
	}
}