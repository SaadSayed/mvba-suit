using System;

using MvbaCore;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class LetterAddressType : NamedConstant<LetterAddressType>
	{
		public static readonly LetterAddressType BranchOffice = new LetterAddressType("branchoffice", "Branch Office", j => j.BranchOffice?.MailingAddress.IsValid() == true ? j.BranchOffice.MailingAddress : null);
		public static readonly LetterAddressType FieldOffice = new LetterAddressType("fieldoffice", "Field Office", j => j.FieldOffice?.MailingAddress.IsValid() == true ? j.FieldOffice.MailingAddress : null);
		[DefaultKey]
		public static readonly LetterAddressType Jurisdiction = new LetterAddressType("jurisdiction", "Jurisdiction", j => j.MailingAddress?.IsValid() == true ? j.MailingAddress : null);
		public static readonly LetterAddressType Alternate = new LetterAddressType("alternate", "Alternate", j => j.AlternateAddress?.IsValid() == true ? j.AlternateAddress : null);
		public static readonly LetterAddressType AlternateReturn = new LetterAddressType("alternatereturn", "Alternate Return", j => j.AlternateReturnAddress?.IsValid() == true ? j.AlternateReturnAddress : null);

		private LetterAddressType(string key, string description, Func<Jurisdiction,Address> getAddressIfValid)
		{
			Description = description;
			GetAddressIfValid = getAddressIfValid;
            if (!description.Equals(key, StringComparison.CurrentCultureIgnoreCase))
            {
                Add(description, this);
            }
            Add(key, this);
		}

		public string Description { get; }
		public Func<Jurisdiction, Address> GetAddressIfValid { get; }
	}
}