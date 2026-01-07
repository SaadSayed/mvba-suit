using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class HoldMap : KeyEntityMap<Hold>
	{
		public const int DescriptionMaxLength = 255;
		public const int HoldCodeMaxLength = 255;
		public const int NameMaxLength = 255;

		public HoldMap()
		{
			Map(x => x.Description).Length(DescriptionMaxLength);
			Map(x => x.HoldCode).Length(HoldCodeMaxLength);
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.Priority);
			Map(x => x.ReportingOnly);
			Map(x => x.IsDataload);
		}
	}
}