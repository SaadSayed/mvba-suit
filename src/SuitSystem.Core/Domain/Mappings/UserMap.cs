using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class UserMap : KeyEntityMap<User>
	{
		public const int FirstNameMaxLength = 255;
		public const int InitialsMaxLength = 255;
		public const int LastNameMaxLength = 255;
		public const int LoginNameMaxLength = 255;
		public const int MiddleNameMaxLength = 255;
		public const int PreferredNameMaxLength = 255;
		public const int EFileTexasEmailMaxLength = 255;
		public const int AliasMaxLength = 255;
		public const int CourtesyTitleMaxLength = 255;
		public const int NameSuffixMaxLength = 255;
		public const int TitleMaxLength = 255;
		public const int BarNumberMaxLength = 255;
		public const int EFileTexasPasswordMaxLength = 300; // db is 500 but we store base64 encoded which means it needs room to expand
		public const int EmailMaxLength = 255;
		public const int SignatureNameMaxLength = 255;
		public const int SignatureFontLetterMaxLength = 2;

		public UserMap()
		{
			Map(x => x.FirstName).Length(FirstNameMaxLength);
			Map(x => x.Initials).Length(InitialsMaxLength);
			Map(x => x.LastName).Length(LastNameMaxLength);
			Map(x => x.LoginName).Length(LoginNameMaxLength);
			Map(x => x.MiddleName).Length(MiddleNameMaxLength);
			Map(x => x.PreferredName).Length(PreferredNameMaxLength);
#pragma warning disable 618
			Map(x => x.CanChangeBankruptcies);
			Map(x => x.CanChangeLookupData);
			Map(x => x.CanChangeBankruptcyLookupData);
			Map(x => x.CanDeactivateCase);
			Map(x => x.CanRequestMassMail);
			Map(x => x.CanChangeOtherUserComments);
			Map(x => x.CanSendLastAction);
			Map(x => x.CanManageDataloads);
			Map(x => x.CanImportHolds);
			Map(x => x.CanSeeOthersEFilingsInTheMasterList);
			Map(x => x.CanEditAccountTaxes);
			Map(x => x.CanChangeFilingStatus);
			Map(x => x.CanDeleteFile);
			Map(x => x.CanChangeTEAData);
			Map(x => x.CanImpersonatePermissions);
			Map(x => x.IsLitigationLegalAssistant);
			Map(x => x.IsAdmin);
#pragma warning restore 618
			Map(x => x.Active);
			Map(x => x.Email).Length(EmailMaxLength);
			Map(x => x.EFileTexasEmail).Length(EFileTexasEmailMaxLength);
			Map(x => x.EFileTexasPassword).Length(EFileTexasPasswordMaxLength);
			Map(x => x.Alias).Length(AliasMaxLength);
			Map(x => x.EnterpriseId);
			HasMany(x => x.SelectedCases)
				.Inverse();
			HasManyToMany(x => x.DataloadNotificationJurisdictions)
				.Cascade.SaveUpdate()
				.Table("JurisdictionDataloadNotificationRecipient");
			HasManyToMany(x => x.SummaryReportJurisdictions)
				.Cascade.SaveUpdate()
				.Table("JurisdictionSummaryReportRecipient");
			Component(x => x.Phone)
				.ColumnPrefix(nameof(User.Phone));
			References(x => x.Office);
			Map(x => x.CourtesyTitle).Length(CourtesyTitleMaxLength);
			Map(x => x.NameSuffix).Length(NameSuffixMaxLength);
			Map(x => x.Title).Length(TitleMaxLength);
			Map(x => x.BarNumber).Length(BarNumberMaxLength);
			Map(x => x.NotaryExpiration);
			Map(x => x.SignatureName).Length(SignatureNameMaxLength);
			Map(x => x.SignatureFontLetter).Length(SignatureFontLetterMaxLength);
		}
	}
}