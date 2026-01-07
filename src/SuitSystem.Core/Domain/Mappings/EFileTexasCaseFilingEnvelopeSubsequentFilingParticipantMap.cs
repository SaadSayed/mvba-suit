using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class EFileTexasCaseFilingEnvelopeSubsequentFilingParticipantMap : DomainEntityMap<EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant>
	{
		public EFileTexasCaseFilingEnvelopeSubsequentFilingParticipantMap()
		{
			References(x => x.EFileTexasCaseFilingEnvelope);
			Map(x => x.ParticipantId);
		}
	}
}