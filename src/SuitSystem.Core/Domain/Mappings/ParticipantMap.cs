using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class ParticipantMap : DomainEntityMap<Participant>
	{
		public const int NameMaxLength = 2000;
		public const int CorporateTaxIdMaxLength = 255;
		public const int SSNMaxLength = 255;
		public const int EmailMaxLength = 255;
		public const int ParticipantTypeMaxLength = 255;

		public ParticipantMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.CorporateTaxId).Length(CorporateTaxIdMaxLength);
			Map(x => x.SSN).Length(SSNMaxLength);
			Map(x => x.Email).Length(EmailMaxLength);
			Component(x => x.Fax)
				.ColumnPrefix(nameof(Participant.Fax));
			Component(x => x.Phone)
				.ColumnPrefix(nameof(Participant.Phone));
			Map(x => x.ParticipantType)
                .CustomType(typeof(NamedConstantUserType<BankruptcyParticipantType>));
			Map(x => x.CustomParticipantType).Length(ParticipantTypeMaxLength);
			References(x => x.BankruptcyCase);
			Component(x => x.Address)
				.ColumnPrefix(nameof(Participant.Address));
			HasManyToMany(x => x.Attorneys)
				.Cascade.SaveUpdate()
				.Table("BankruptcyParticipantAttorney");
			HasMany(x => x.OtherNames)
				.OrderBy(nameof(AlternateName.DisplayOrderNumber))
				.Cascade.AllDeleteOrphan()
				.Inverse();
			Map(x => x.DisplayOrderNumber);
			Map(x => x.ServiceType)
				.CustomType(typeof(NamedConstantUserType<BankruptcyServiceType>));
			Map(x => x.Inactive);
		}
	}
}