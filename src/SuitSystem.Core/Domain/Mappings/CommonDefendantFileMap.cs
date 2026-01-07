using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CommonDefendantFileMap : DomainEntityMap<CommonDefendantFile>
	{
		public const int DescriptionMaxLength = 1000;
		public const int FileNameLength = 255;

		public CommonDefendantFileMap()
		{
			Map(x => x.Description).Length(DescriptionMaxLength);
			Map(x => x.FileName).Length(FileNameLength);
			Map(x => x.UpdateDate);
			Map(x => x.CreateDate);
			Map(x => x.IsPublic);
			References(x => x.CreatedBy);
			References(x => x.UpdatedBy);
			References(x => x.CommonDefendant);
		}
	}
}