using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class EFileTexasCaseFilingEnvelopeServiceContactMap : DomainEntityMap<EFileTexasCaseFilingEnvelopeServiceContact>
	{
        public const int NameMaxLength = 50;
        public const int EmailMaxLength = 255;

        public EFileTexasCaseFilingEnvelopeServiceContactMap()
		{
			References(x => x.EFileTexasCaseFilingEnvelope);
			Map(x => x.ServiceContactGuid);
			Map(x => x.FirstName).Length(NameMaxLength);
			Map(x => x.LastName).Length(NameMaxLength);
			Map(x => x.Email).Length(EmailMaxLength);
		}
	}
}