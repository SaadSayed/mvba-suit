using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class NameAddressModelForTemplates : IEquatable<NameAddressModelForTemplates>
	{
		public string MailingAddress { get; set; }
		public string Name { get; set; }

		public bool Equals(NameAddressModelForTemplates other)
		{
			if (other is null)
			{
				return false;
			}

			if (ReferenceEquals(this, other))
			{
				return true;
			}

			return Name == other.Name && MailingAddress == other.MailingAddress;
		}
	}
}