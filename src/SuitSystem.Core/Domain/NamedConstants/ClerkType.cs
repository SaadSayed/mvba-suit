using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ClerkType : NamedConstant<ClerkType>
	{
		public static readonly ClerkType CountyClerk = new ClerkType("County Clerk", "County Clerk");
		public static readonly ClerkType DistrictClerk = new ClerkType("District Clerk", "District Clerk");

		private ClerkType(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
	}
}