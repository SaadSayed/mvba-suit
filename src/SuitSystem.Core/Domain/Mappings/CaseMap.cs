using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class CaseMap : DomainEntityMap<Case>
	{
		public const int DefendantStylingMaxLength = 1000;
		public const int PlaintiffStylingMaxLength = 1000;
		public const int CaseAlertMaxLength = 1000;
		public const int CauseNumberMaxLength = 255;
		public const int ControlNumberMaxLength = 255;
		public const int CauseListControlNumberMaxLength = 255;
		public const int CaseTrackingIdMaxLength = 255;

		public CaseMap()
		{
			Map(x => x.ShouldBeDeleted);
			Map(x => x.CauseListDisplayOrderNumber);
			Map(x => x.CauseNumber).Length(CauseNumberMaxLength);
			Map(x => x.ControlNumber).Length(ControlNumberMaxLength);
			Map(x => x.CauseListControlNumber).Length(CauseListControlNumberMaxLength);
			Map(x => x.Inactive, "InActive");
			Map(x => x.CaseTrackingId).Length(CaseTrackingIdMaxLength);
			Map(x => x.BankruptciesLastChecked);
			Map(x => x.TaxesLastChecked);
			Map(x => x.CaseAlert).Length(CaseAlertMaxLength);
			Map(x => x.CaseAlertDate);
			References(x => x.CaseAlertUser);
			Map(x => x.DateCreated);
			Map(x => x.PlaintiffStyling).Length(PlaintiffStylingMaxLength);
			Map(x => x.DefendantStyling).Length(DefendantStylingMaxLength);
			Map(x => x.FilingCourtType)
				.CustomType(typeof(NamedConstantUserType<CourtType>));
			Map(x => x.JudgmentType)
				.CustomType(typeof(NamedConstantUserType<JudgmentType>));
			References(x => x.FilingCounty);
			References(x => x.FilingCourt);
			Map(x => x.FileDate);
			Map(x => x.LatestPetitionAmendFileDate);
			Map(x => x.LatestInterventionAmendFileDate);
			Map(x => x.PetitionAmendNumber);
			Map(x => x.InterventionAmendNumber);
			Map(x => x.JudgmentDate);
			Map(x => x.Hash);
			Map(x => x.SuitType)
				.CustomType(typeof(NamedConstantUserType<SuitType>));
			Map(x => x.CaseStatus)
				.CustomType(typeof(NamedConstantUserType<SuitCaseStatusType>));
			References(x => x.LegalAssistant);
			HasMany(x => x.CaseHistory)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.CaseFees)
				.OrderBy(nameof(CaseFee.DisplayOrderNumber))
				.Cascade.All()
				.Inverse();
			HasMany(x => x.Parties)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.Defendants)
				.OrderBy(nameof(Defendant.DisplayOrderNumber))
				.Cascade.All()
				.Inverse();
			HasMany(x => x.Answers)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.Tracts)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.SaleCases)
				.Cascade.None()
				.Inverse();
			HasMany(x => x.SettingCases)
				.Cascade.None()
				.Inverse();
			HasMany(x => x.EFileTexasCaseFilingEnvelopes)
				.Cascade.None()
				.Inverse();
			HasManyToMany(x => x.Bankruptcies)
				.Cascade.SaveUpdate()
				.Table("SuitBankruptcy");
		}

		
	}
}