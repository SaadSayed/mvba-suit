using System;

using SuitSystem.Core.Common.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class BankruptcyAttorneyModelForTemplates : IEquatable<BankruptcyAttorneyModelForTemplates>
	{
		public ContactDetails Address { get; set; }
		public string EmailAddress { get; set; }
		public string FirmName { get; set; }
		public string FormattedAddress { get; set; }
		public string Name { get; set; }

		public bool Equals(BankruptcyAttorneyModelForTemplates other)
		{
			if (other is null)
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return Name == other.Name;
		}
	}
}