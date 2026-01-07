using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class LegalDocumentMap : DomainEntityMap<LegalDocument>
	{
		public const int NameMaxLength = 1000;
		public const int BaseFileNameMaxLength = 30;

		public LegalDocumentMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.BaseFileName).Length(BaseFileNameMaxLength);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.FilingType)
				.CustomType(typeof(NamedConstantUserType<EFileTexasFilingType>));
			Map(x => x.IsSuitCaseType);
			Map(x => x.IsTaxWarrantCaseType);
			Map(x => x.IsBankruptcyCaseType);
			Map(x => x.DocumentType)
				.CustomType(typeof(NamedConstantUserType<DocumentType>));
			Map(x => x.Inactive);
		    HasMany(x => x.FilingCodeConfigurations)
		        .Cascade.All()
		        .Inverse();
		}
	}
}