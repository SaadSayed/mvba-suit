using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Constants
{
	public class SubjurisdictionType : NamedConstant<SubjurisdictionType>
	{
		public static readonly SubjurisdictionType School = new SubjurisdictionType("School");
		public static readonly SubjurisdictionType WaterDistrict = new SubjurisdictionType("Water District");
		public static readonly SubjurisdictionType FireDistrict = new SubjurisdictionType("Fire District");
		public static readonly SubjurisdictionType CollegeDistrict = new SubjurisdictionType("College District");
		public static readonly SubjurisdictionType AppraisalDistrict = new SubjurisdictionType("Appraisal District");
		public static readonly SubjurisdictionType County = new SubjurisdictionType("County");
		public static readonly SubjurisdictionType City = new SubjurisdictionType("City");
		public static readonly SubjurisdictionType RoadDistrict = new SubjurisdictionType("Road District");
		public static readonly SubjurisdictionType NavigationDistrict = new SubjurisdictionType("Navigation District");
		public static readonly SubjurisdictionType HospitalDistrict = new SubjurisdictionType("Hospital District");
		public static readonly SubjurisdictionType UtilityDistrict = new SubjurisdictionType("Utility District");
		public static readonly SubjurisdictionType DrainageDistrict = new SubjurisdictionType("Drainage District");
		[DefaultKey]
		public static readonly SubjurisdictionType Other = new SubjurisdictionType("Other");
		public static readonly SubjurisdictionType EmergencyDistrict = new SubjurisdictionType("Emergency District");
		public static readonly SubjurisdictionType VehicleInventory = new SubjurisdictionType("Vehicle Inventory");

		private SubjurisdictionType([NotNull] string description)
		{
			Add(description, this);
			Description = description;
		}

		[NotNull]
		public string Description { get; }
	}
}