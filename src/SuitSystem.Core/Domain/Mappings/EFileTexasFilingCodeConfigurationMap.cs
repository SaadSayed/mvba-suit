using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class EFileTexasFilingCodeConfigurationMap : DomainEntityMap<EFileTexasFilingCodeConfiguration>
	{
		public const int CodeMaxLength = 255;
		public const int NameMaxLength = 255;
		public const int EFileTexasDocumentTypeCodeMaxLength = 255;
		public const int EFileTexasDocumentTypeNameMaxLength = 255;

		public EFileTexasFilingCodeConfigurationMap()
		{
			Map(x => x.Code).Length(CodeMaxLength);
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.FilingType)
				.CustomType(typeof(NamedConstantUserType<EFileTexasFilingType>));
			Map(x => x.EFileTexasDocumentTypeCode).Length(EFileTexasDocumentTypeCodeMaxLength);
			Map(x => x.EFileTexasDocumentTypeName).Length(EFileTexasDocumentTypeNameMaxLength);
			References(x => x.LegalDocument);
			Map(x => x.CaseType)
				.CustomType(typeof(NamedConstantUserType<EFileTexasConfigurationType>));
			References(x => x.StateCourt);
			References(x => x.County);
			HasMany(x => x.EFileTexasFilingComponents)
				.Cascade.All()
				.Inverse();
		}
	}
}