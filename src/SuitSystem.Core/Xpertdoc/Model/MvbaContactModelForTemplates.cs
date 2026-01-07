using System;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[Serializable]
	public class MvbaContactModelForTemplates
	{
		public string BranchOfficeContactPhone { get; set; }
		public string ContactOfficeName { get; set; }
		public string ContactPerson { get; set; }
		public string ContactPhone { get; set; }
		public bool HasContactPerson { get; set; }

		public override bool Equals(object obj)
		{
            if (!(obj is MvbaContactModelForTemplates other))
			{
				return false;
			}

			return Equals(other);
		}

		protected bool Equals(MvbaContactModelForTemplates other)
		{
			return string.Equals(BranchOfficeContactPhone, other.BranchOfficeContactPhone) && string.Equals(ContactOfficeName, other.ContactOfficeName) && string.Equals(ContactPerson, other.ContactPerson) && string.Equals(ContactPhone, other.ContactPhone) && HasContactPerson == other.HasContactPerson;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(BranchOfficeContactPhone, ContactOfficeName, ContactPerson, ContactPhone, HasContactPerson);
		}
	}
}