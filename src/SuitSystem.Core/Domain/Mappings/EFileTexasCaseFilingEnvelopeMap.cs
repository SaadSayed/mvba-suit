using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class EFileTexasCaseFilingEnvelopeMap : DomainEntityMap<EFileTexasCaseFilingEnvelope>
	{
		public const int DocketIdMaxLength = 255;
		public const int EnvelopeNameMaxLength = 255;
		public const int ErrorMessageMaxLength = 255;
		public const int FilingEnvelopeIdMaxLength = 255;
		public const int FilingGuidMaxLength = 255;
		public const int MessageIdMaxLength = 255;

		public EFileTexasCaseFilingEnvelopeMap()
		{
			References(x => x.Case);
			References(x => x.Submitter);
			References(x => x.SigningAttorney);
			Map(x => x.DateQueued);
			Map(x => x.DateSent);
			Map(x => x.DateCancelled);

			Map(x => x.FilingGuid).Length(FilingGuidMaxLength);
			Map(x => x.FilingEnvelopeId).Length(FilingEnvelopeIdMaxLength);
			Map(x => x.DocketId).Length(DocketIdMaxLength);
			Map(x => x.DocumentFiledDate);
			Map(x => x.ErrorMessage).Length(ErrorMessageMaxLength);
			Map(x => x.EnvelopeName).Length(EnvelopeNameMaxLength);
			Map(x => x.LastUpdatedAt);
			References(x => x.LastUpdatedBy);
			Map(x => x.CreateDate);
			Map(x => x.MessageId).Length(MessageIdMaxLength);
            Map(x => x.EFilingApi)
                .CustomType(typeof(NamedConstantUserType<EFilingApi>));
            Map(x => x.ServiceType)
                .CustomType(typeof(NamedConstantUserType<EFileTexasEnvelopeServiceType>));
            References(x => x.CreatedBy);
			HasMany(x => x.EFileTexasDocumentFilings)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.ServiceContacts)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.SubsequentFilingParticipants)
				.Cascade.All()
				.Inverse();
		}
	}
}