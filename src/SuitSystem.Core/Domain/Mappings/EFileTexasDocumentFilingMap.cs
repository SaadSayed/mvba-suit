using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class EFileTexasDocumentFilingMap : DomainEntityMap<EFileTexasDocumentFiling>
	{
		public const int ReasonMaxLength = 1024;
		public const int ReviewCommentsMaxLength = 1024;
		public const int ErrorMessageMaxLength = 1024;
		public const int FilingNameMaxLength = 255;
		public const int FilingSubmissionCommentMaxLength = 1024;
		public const int FilingGuidMaxLength = 50;

		public EFileTexasDocumentFilingMap()
		{
			References(x => x.EFileTexasCaseFilingEnvelope);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.Reason).Length(ReasonMaxLength);
			Map(x => x.ReviewComments).Length(ReviewCommentsMaxLength);
			Map(x => x.ErrorMessage).Length(ErrorMessageMaxLength);
			Map(x => x.Status)
				.Column("FilingStatusCode")
				.CustomType(typeof(NamedConstantUserType<EFileTexasFilingStatus>));
			Map(x => x.DateCompleted);
			Map(x => x.FilingName).Length(FilingNameMaxLength);
			Map(x => x.FilingSubmissionComment).Length(FilingSubmissionCommentMaxLength);
			Map(x => x.FilingGuid).Length(FilingGuidMaxLength);
			HasMany(x => x.EFileTexasDocuments)
				.Cascade.All()
				.Inverse();
		}
	}
}