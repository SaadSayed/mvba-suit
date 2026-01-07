using System;

namespace SuitSystem.Core.Common.Xpertdoc.Model
{
	[Serializable]
	public class ContactDetailsState
	{
		public string Name { get; set; }
		public string StateCode { get; set; }

		public override bool Equals(object obj)
		{
            if (!(obj is ContactDetailsState other))
			{
				return false;
			}

			return string.Equals(Name, other.Name) && string.Equals(StateCode, other.StateCode);
		}

		public bool Equals(ContactDetailsState other)
		{
			return string.Equals(Name, other.Name) && string.Equals(StateCode, other.StateCode);
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(Name, StateCode);
		}
	}
}