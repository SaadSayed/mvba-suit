using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CommonBankruptcyTrusteeMap : DomainEntityMap<CommonBankruptcyTrustee>
	{
		public const int NameMaxLength = 2000;
		public const int EmailMaxLength = 255;

		public CommonBankruptcyTrusteeMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.Email).Length(EmailMaxLength);
			Component(x => x.Fax)
				.ColumnPrefix(nameof(Participant.Fax));
			Component(x => x.Address)
				.ColumnPrefix(nameof(Participant.Address));
			Component(x => x.Phone)
				.ColumnPrefix(nameof(Participant.Phone));
		}
	}
}