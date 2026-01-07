using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class EFileTexasLeadDocumentOptionalServiceMap : DomainEntityMap<EFileTexasLeadDocumentOptionalService>
	{
		public const int CodeMaxLength = 50;
		public const int DescriptionMaxLength = 255;

		public EFileTexasLeadDocumentOptionalServiceMap()
		{
			References(x => x.EFileTexasDocument);
			Map(x => x.Code).Length(CodeMaxLength);
			Map(x => x.Description).Length(DescriptionMaxLength);
			Map(x => x.Multiplier);
		}
	}
}