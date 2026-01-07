using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class JurisdictionMap : KeyEntityMap<Jurisdiction>
	{
		public const int ContractLongNameMaxLength = 255;
		public const int ContractSortNameMaxLength = 255;
		public const int DataloadKeyMaxLength = 255;
		public const int JurisdictionCodeMaxLength = 255;
		public const int MvbaContactPersonMaxLength = 255;
		public const int PlaintiffLongNameMaxLength = 255;
		public const int OneOffDataloadKeyMaxLength = 255;
		public const int TaxCollectorNameMaxLength = 255;
		public const int TaxCollectorSurnameMaxLength = 255;
		public const int TaxCollectorTitleMaxLength = 255;
		public const int ContractDateMaxLength = 255;
		public const int LitigationClientNameMaxLength = 255;
		public const int LitigationClientAcronymMaxLength = 255;
		public const int LitigationOfficerNameMaxLength = 255;
		public const int AppraisalOfficerTitleMaxLength = 255;
		public const int AppraisalOfficerNameMaxLength = 255;
		public const int AppraisalOfficerSurnameMaxLength = 255;
		public const int AppraisalLitigationContractDateMaxLength = 255;
		public const int AlternatePhoneNumberMaxLength = 255;
		public const int FormatMaxLength = 255;
		public const int LitigationARBNameMaxLength = 255;

		public JurisdictionMap()
		{
			Map(x => x.BaseTaxType)
				.CustomType(typeof(NamedConstantUserType<BaseTaxType>));
			Map(x => x.PaymentAddressType)
				.CustomType(typeof(NamedConstantUserType<PaymentAddressType>));
			Map(x => x.ClientSoftware)
				.CustomType(typeof(NamedConstantUserType<ClientSoftwareType>));
			Map(x => x.CollectsTitleResearchFee);
			Map(x => x.ContractLongName).Length(ContractLongNameMaxLength);
			Map(x => x.ContractSortName).Length(ContractSortNameMaxLength);
			Map(x => x.DataLoadKey).Length(DataloadKeyMaxLength);
			References(x => x.County);
			Map(x => x.CreateTaxSchedule);
			Map(x => x.GenerateLisPendens);
			Map(x => x.JurisdictionCode).Length(JurisdictionCodeMaxLength);
			Map(x => x.OneOffDataLoadKey).Length(OneOffDataloadKeyMaxLength);
			Component(x => x.MailingAddress)
				.ColumnPrefix(nameof(Jurisdiction.MailingAddress));
			Component(x => x.AlternateAddress)
				.ColumnPrefix(nameof(Jurisdiction.AlternateAddress));
			Component(x => x.AlternateReturnAddress)
				.ColumnPrefix(nameof(Jurisdiction.AlternateReturnAddress));
			Component(x => x.BankruptcyReturnAddress)
				.ColumnPrefix(nameof(Jurisdiction.BankruptcyReturnAddress));
			References(x => x.BranchOffice);
			References(x => x.FieldOffice);
			References(x => x.LetterheadOffice);
			References(x => x.SuitContactOffice);
			Component(x => x.Phone)
				.ColumnPrefix(nameof(Jurisdiction.Phone));
			Component(x => x.SuitAlternatePhone)
				.ColumnPrefix(nameof(Jurisdiction.SuitAlternatePhone));
			Map(x => x.MvbaContactPerson).Length(MvbaContactPersonMaxLength);
			HasMany(x => x.Subjurisdictions)
				.Inverse()
				.Cascade.All();
			HasMany(x => x.JurisdictionPropertyTypes)
				.Inverse()
				.Cascade.All();
			HasMany(x => x.Entities)
				.Inverse()
				.Cascade.All();
			HasMany(x => x.BTotalPriorities)
				.OrderBy(nameof(JurisdictionBTotalsBucketPriority.DisplayOrderNumber))
				.Inverse()
				.Cascade.All();
			Map(x => x.PlaintiffLongName).Length(PlaintiffLongNameMaxLength);
			Map(x => x.TaxCollectorName).Length(TaxCollectorNameMaxLength);
			Map(x => x.TaxCollectorTitle).Length(TaxCollectorTitleMaxLength);
			Map(x => x.TaxCollectorSurname).Length(TaxCollectorSurnameMaxLength);
			Map(x => x.TaxCollectorCourtesyTitle)
				.CustomType(typeof(NamedConstantUserType<CourtesyTitleType>));
			Map(x => x.TitleResearchFee);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.SubjurisdictionsArePlaintiffs);
			Map(x => x.Inactive);
			Map(x => x.ContractDate);
			Map(x => x.DefaultLetterheadAddressType)
				.CustomType(typeof(NamedConstantUserType<LetterAddressType>));
			Map(x => x.DefaultReturnAddressType)
				.CustomType(typeof(NamedConstantUserType<LetterAddressType>));
			Map(x => x.MayNotice);
			Map(x => x.Client3311);
			Map(x => x.TaxLien);
			Map(x => x.AlternatePhoneNumber).Length(AlternatePhoneNumberMaxLength);
#pragma warning disable 618
			Map(x => x.NumberOfAccountsPerLetter);
#pragma warning restore 618
			Map(x => x.Format);
			Map(x => x.DefaultLetterPhoneNumberType)
				.CustomType(typeof(NamedConstantUserType<LetterPhoneNumberType>));
			Map(x => x.SendSummaryReportQuarterly);
			Map(x => x.IncludeSuitFeesForMassMail);
			Map(x => x.TaxCalcRoundingType)
				.CustomType(typeof(NamedConstantUserType<TaxCalcRoundingType>));
			Map(x => x.TaxCalcCombinePenaltyAndInterest);
			Map(x => x.TaxCalcRoundMoisFeesSeparately);
			Map(x => x.NumberOfDaysToPostDateLetters);
			Map(x => x.TacLetterCopies);
			Map(x => x.CoverLetterToTac);
			Map(x => x.SendIntervenorPetition);
			Map(x => x.TacPetitionCopy);
			References(x => x.SigningAttorney);
			References(x => x.SecondaryAttorney);
			References(x => x.LegalAssistant);
			HasManyToMany(x => x.FilingCounties)
				.Cascade.SaveUpdate()
				.Table("JurisdictionCollectionCounties");
			HasManyToMany(x => x.SummaryReportRecipients)
				.Cascade.SaveUpdate()
				.Table("JurisdictionSummaryReportRecipient");
			HasManyToMany(x => x.DataloadNotificationRecipients)
				.Cascade.SaveUpdate()
				.Table("JurisdictionDataloadNotificationRecipient");
			Map(x => x.IgnoreClientSuitCauseNumber);
            Map(x => x.IgnoreClientBankruptcyCodes);
            Map(x => x.IsTaxCollectionJurisdiction);
			Map(x => x.IsLitigationJurisdiction);
			Map(x => x.LitigationClientName).Length(LitigationClientNameMaxLength);
			Map(x => x.LitigationClientAcronym).Length(LitigationClientAcronymMaxLength);
			Map(x => x.LitigationOfficerName).Length(LitigationOfficerNameMaxLength);
			Map(x => x.AppraisalOfficerCourtesyTitle)
				.CustomType(typeof(NamedConstantUserType<CourtesyTitleType>));
			Map(x => x.AppraisalOfficerTitle).Length(AppraisalOfficerTitleMaxLength);
			Map(x => x.AppraisalOfficerName).Length(AppraisalOfficerNameMaxLength);
			Map(x => x.AppraisalOfficerSurname).Length(AppraisalOfficerSurnameMaxLength);
			Map(x => x.AppraisalLitigationContractDate).Length(AppraisalLitigationContractDateMaxLength);
			Map(x => x.EntityType)
				.CustomType(typeof(NamedConstantUserType<JurisdictionEntityType>));
			Map(x => x.LitigationARBName).Length(LitigationARBNameMaxLength);
			Map(x => x.LitigationJudgmentVersion);
			Map(x => x.LitigationPropertyTableVersion);
		}
	}
}