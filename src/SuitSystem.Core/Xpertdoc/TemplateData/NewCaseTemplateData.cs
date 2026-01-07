using System;
using System.Collections.Generic;
using System.Linq;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class NewCaseTemplateData :
		IHaveActiveDefendants,
		IHaveActiveTracts,
		IHaveAlternateServiceMethods,
		IHaveAnswers,
		IHaveAnswersWithoutProSe,
		IHaveProSeAnswers,
		IHaveCivilCaseInfoSheetData,
		IHaveCommonCoPlaintiffPetitionLanguage,
		IHaveCoPlaintiffs,
		IHaveCountyClerk,
		IHaveDamageAmountText,
		IHaveDefendantNeedsCertificateOfService,
		IHaveDocumentTitle,
		IHaveFederalGovernmentAsDefendant,
		IHaveFileDate,
		IHaveFilingCounty,
		IHaveIssueDate,
		IHaveMvbaPartyNames,
		IHaveNewspaper,
		IHaveNotaryCounty,
		IHaveParties,
		IHaveLetterDate,
		IHaveUserInitials,
		IHaveReturnDate,
		IHaveSecondaryAttorney,
		IHaveSelectedDefendants,
		IHaveCoverLetterForPetitionDefendants,
		IHaveSelectedTracts,
		IHaveServedDefendantsWithoutAnswers,
		IHaveSignDate,
		IHaveSigningAttorney,
		IHaveTaxDue,
		IHaveTaxRecordSummary,
		IHaveTitleStyling,
		IScheduleATemplateData,
		IXpertdocTemplateData
	{
        public bool AllIntervenorsHaveTaxesDue { get; } = true;
        public decimal TotalTaxDueThirdMonth { get; set; }

		public IList<DefendantModelForTemplates> ActiveDefendants { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> ActiveDefendantNames { get; set; } = new List<string>();
        public IList<string> ActiveDefendantDescriptionsWithCapacity { get; set; } = new List<string>();
        public IReadOnlyList<TractModelForTemplates> ActiveTracts { get; set; } = new List<TractModelForTemplates>();
        public string CombinedTaxAssessorTitles { get; set; }
		public decimal TotalMarketValue { get; set; }
		public string AlternateServiceMethods { get; set; }
		public string Answers { get; set; }
		public bool HasAnswers { get; set; }
		public IList<string> ActiveDefendantNamesPageTwo { get; set; }
		public bool NeedSecondPageOfDefendants { get; set; }
		public bool NeedSecondPageOfPlaintiffs { get; set; }
		public IList<string> PlaintiffNamesPageTwo { get; set; }
		public bool CheckPart4Checkbox { get; set; }
		public bool HasPetitionLanguage { get; set; }
		public string PetitionLanguage { get; set; }
		public bool HasMunicipalLienCoPlaintiffAmount { get; set; }
		[JsonIgnore]
		public bool HasCoPlaintiffs => CoPlaintiffs.Any();
		public IList<string> CoPlaintiffs { get; set; } = new List<string>();
        public ContactDetails ClerkContactDetails { get; set; }
		public string ClerkName { get; set; }
		public bool AnyDefendantNeedsCertificateOfService { get; set; }
		public string DocumentTitle { get; set; }
		public bool HasFederalGovernmentAsDefendant { get; set; }
		public bool HasNonFederalDefendant { get; set; }
		public DateTime? FileDate { get; set; }
		public string FilingCounty { get; set; }
		public string CountySeat { get; set; }
		public string ExecutingOfficerName { get; set; }
		public string IssueDate { get; set; }
		public bool ClerkHandlesCiteByPost { get; set; }
		public IList<string> MvbaIntervenorNames { get; set; } = new List<string>();
        public IList<string> MvbaPartyNames { get; set; } = new List<string>();
        public IList<string> MvbaCollectingForList { get; set; }
		public IList<string> MvbaPlaintiffNames { get; set; } = new List<string>();
        public string NewspaperName { get; set; }
		public string NotaryCounty { get; set; }
		public bool IsSuit { get; set; }
		public IList<PartyModelForTemplates> Intervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> ActualIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> PotentialIntervenors { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> MvbaIntervenors { get; set; }
		public IList<PartyModelForTemplates> Plaintiffs { get; set; } = new List<PartyModelForTemplates>();
        public bool IrsIsAParty { get; set; }
		[JsonIgnore]
		public bool HasIntervenors => Intervenors.Any();
		[JsonIgnore]

		public IList<string> PlaintiffNames => Plaintiffs.Select(x => x.Name).ToList();
		[JsonIgnore]

		public bool HasActualIntervenors => ActualIntervenors.Any();
		[JsonIgnore]

		public bool HasPotentialIntervenors => PotentialIntervenors.Any();
		[JsonIgnore]

		public IList<string> IntervenorNames => Intervenors.Select(x => x.Name).ToList();
		[JsonIgnore]

		public IList<string> ActualIntervenorNames => ActualIntervenors.Select(x => x.Name).ToList();
		[JsonIgnore]

		public IList<string> PotentialIntervenorNames => PotentialIntervenors.Select(x => x.Name).ToList();

		public IList<PartyModelForTemplates> Parties { get; set; } = new List<PartyModelForTemplates>();
        public IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
		public string PartyType { get; set; }
		public string ReturnDate { get; set; }
		public bool HasSecondaryAttorney { get; set; }
		public AttorneyModelForTemplates SecondaryAttorney { get; set; }
		public bool HasSelectedDefendants { get; set; }
		public IList<string> SelectedDefendantNames { get; set; } = new List<string>();
        public IList<DefendantModelForTemplates> SelectedDefendants { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> SelectedDefendantDescriptionsWithCapacity { get; set; } = new List<string>();
        public IList<string> SelectedDefendantDescriptions { get; set; }
		public bool HasSelectedTracts { get; set; }
		public IReadOnlyList<TractModelForTemplates> SelectedTracts { get; set; } = new List<TractModelForTemplates>();
        public string ServedDefendants { get; set; }
		public bool HasServedDefendantsWithoutAnswers { get; set; }
		public string SignDate { get; set; }
		public string SignYear { set; get; }
		public AttorneyModelForTemplates SigningAttorney { get; set; }
		public decimal TotalBaseTaxDue { get; set; }
		public decimal TotalTaxDue { get; set; }
		public decimal TotalTaxDueNext { get; set; }
		public TitleStylingTemplateData TitleStylingTemplateData { get; set; }
		// ReSharper disable once IdentifierTypo
		[JsonIgnore]
		public IList<string> PlaintiffCollectingFors => Plaintiffs.Select(x => x.CollectingFor).ToList();
		public TaxRecordSummaryTemplateData TaxRecordSummaryTemplateData { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public string ProSeAnswers { get; set; }
		public bool HasProSeAnswers { get; set; }
		public string AnswersWithoutProSe { get; set; }
		public bool HasAnswersWithoutProSe { get; set; }
		public IList<LetterDefendantModelForTemplates> CoverLetterForPetitionDefendants { get; set; }
		public DateTime? LetterDate { get; set; }
		public string UserInitials { get; set; }
		public string DamageAmountText { get; set; }
		public bool HasDamageAmountText { get; set; }
	}
}