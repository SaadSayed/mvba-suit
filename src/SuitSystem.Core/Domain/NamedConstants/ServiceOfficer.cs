using System;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class ServiceOfficer : NamedConstant<ServiceOfficer>
	{
		[DefaultKey]
		public static readonly ServiceOfficer Constable = new ServiceOfficer(LawOfficerType.Constable.Key, LawOfficerType.Constable.Description);
		public static readonly ServiceOfficer DistrictClerk = new ServiceOfficer("clerk", "District Clerk");
		public static readonly ServiceOfficer PrivateProcessServer = new ServiceOfficer("private", "Private Process Server");
		public static readonly ServiceOfficer Sheriff = new ServiceOfficer(LawOfficerType.Sheriff.Key, LawOfficerType.Sheriff.Description);

		private ServiceOfficer(string key, string description)
		{
			Description = description;
			if (!string.Equals(key,description,StringComparison.InvariantCultureIgnoreCase))
			{
				Add(description, this);
			}
			Add(key, this);
		}

		public string Description { get; }
	}
}