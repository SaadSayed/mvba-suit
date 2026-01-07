using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class EFileTexasDocumentMap : DomainEntityMap<EFileTexasDocument>
	{
		public const int FileNameMaxLength = 255;
		public const int DocumentTypeCodeMaxLength = 50;
		public const int FilingComponentCodeMaxLength = 50;
		public const int DescriptionMaxLength = 255;

		public EFileTexasDocumentMap()
		{
			References(x => x.EFileTexasDocumentFiling);
			Map(x => x.FileName);
			Map(x => x.DocumentTypeCode);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.CreateDate);
			Map(x => x.Stamped);
            Map(x => x.FilingComponentCode);
            Map(x => x.Description).Length(DescriptionMaxLength);
			References(x => x.CreatedBy);
			References(x => x.LegalDocument);
			Map(x => x.EFileTexasDocumentType)
				.CustomType(typeof(NamedConstantUserType<EFileTexasDocumentType>));
			HasMany(x => x.OptionalServices)
				.Cascade.All()
				.Inverse();
		}
	}
}