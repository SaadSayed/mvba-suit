using FluentNHibernate.Mapping;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class AttorneyMap : KeyEntityMap<Attorney>
	{
		public const int NameMaxLength = 255;
		public const int SignatureMaxLength = 255;
		public const int SignatureFontMaxLength = 1;
		public const int BarNumberMaxLength = 255;
		public const int EmailAddressMaxLength = 255;
		public const int InitialsMaxLength = 255;
		public const int EFileTexasGuidMaxLength = 255;
		public const int SignatureEmailMaxLength = 255;
		public const int EFileTexasServiceContactGuidMaxLength = 255;
		public const int EFileTexasServiceContactEmailMaxLength = 255;
		public const int LoginNameMaxLength = 255;
		public const int CourtesyTitleMaxLength = 255;

		public AttorneyMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.LoginName).Length(LoginNameMaxLength);
			Map(x => x.Signature).Length(SignatureMaxLength);
			Map(x => x.SignatureFont).Length(SignatureFontMaxLength);
			Map(x => x.Initials).Length(InitialsMaxLength);
			Map(x => x.BarNumber).Length(BarNumberMaxLength);
			Map(x => x.IsLitigationAttorney);
			Map(x => x.CourtesyTitle).Length(CourtesyTitleMaxLength);
			Map(x => x.Gender)
				.CustomType(typeof(NamedConstantUserType<Gender>));
			Map(x => x.EmailAddress).Length(EmailAddressMaxLength);
			Map(x => x.EFileTexasGuid).Length(EFileTexasGuidMaxLength);
			Map(x => x.EFileTexasServiceContactGuid).Length(EFileTexasServiceContactGuidMaxLength);
			Map(x => x.EFileTexasServiceContactEmail).Length(EFileTexasServiceContactEmailMaxLength);
			Map(x => x.EFileTexasServiceContactLastUpdated);
			Component(x => x.Phone)
				.ColumnPrefix("Phone");
			Map(x => x.Active);
			Map(x => x.SignatureEmail).Length(SignatureEmailMaxLength);
			Map(x => x.IsDefaultBankruptcyAttorney);
			Map(x => x.EnterpriseId);
			References(x => x.Office);
		}
	}

	[UsedImplicitly]
	public sealed class NonMvbaAttorneyMap : ComponentMap<NonMvbaAttorney>
	{
		public NonMvbaAttorneyMap()
		{
			Map(x => x.Name);
			Map(x => x.BarNumber);
			Map(x => x.FirmName);
			Map(x => x.EmailAddress);
			Map(x => x.EFileTexasServiceContactGuid);
			Map(x => x.EFileTexasServiceContactEmail);
			Map(x => x.EFileTexasServiceContactLastUpdated);
			Component(x => x.Address);
			Component(x => x.Phone).ColumnPrefix("Phone");
			Component(x => x.Fax).ColumnPrefix("Fax");
		}
	}
}