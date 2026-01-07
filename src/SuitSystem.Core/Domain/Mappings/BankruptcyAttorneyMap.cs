using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class BankruptcyAttorneyMap : DomainEntityMap<BankruptcyAttorney>
	{
		public const int NameMaxLength = 255;
		public const int FirmNameMaxLength = 255;
		public const int EmailMaxLength = 255;

		public BankruptcyAttorneyMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.FirmName).Length(FirmNameMaxLength);
			Map(x => x.Email).Length(EmailMaxLength);
			Map(x => x.ParticipantTypeIsUncertain);
			Component(x => x.Fax)
				.ColumnPrefix(nameof(BankruptcyAttorney.Fax));
			Component(x => x.Phone)
				.ColumnPrefix(nameof(BankruptcyAttorney.Phone));
			Component(x => x.Address);
			References(x => x.BankruptcyCase);
			HasManyToMany(x => x.RepresentedParties)
				.Cascade.SaveUpdate()
				.Inverse()
				.Table("BankruptcyParticipantAttorney");
			Map(x => x.DisplayOrderNumber);
			Map(x => x.ServiceType)
				.CustomType(typeof(NamedConstantUserType<BankruptcyServiceType>));
			Map(x => x.IsProSe);
			Map(x => x.Inactive);
		}
	}
}