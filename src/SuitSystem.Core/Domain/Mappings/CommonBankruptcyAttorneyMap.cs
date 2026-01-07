using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CommonBankruptcyAttorneyMap : DomainEntityMap<CommonBankruptcyAttorney>
	{
		public const int NameMaxLength = 255;
		public const int FirmNameMaxLength = 255;
		public const int EmailMaxLength = 255;

		public CommonBankruptcyAttorneyMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.FirmName).Length(FirmNameMaxLength);
			Map(x => x.Email).Length(EmailMaxLength);
			Component(x => x.Fax)
				.ColumnPrefix(nameof(BankruptcyAttorney.Fax));
			Component(x => x.Phone)
				.ColumnPrefix(nameof(Participant.Phone));
			Component(x => x.Address)
				.ColumnPrefix(nameof(Participant.Address));
		}
	}
}