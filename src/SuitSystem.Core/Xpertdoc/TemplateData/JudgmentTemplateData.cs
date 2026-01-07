using System;
using System.Collections.Generic;
using System.Linq;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.FieldMappers;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class JudgmentTemplateData :
		IHaveActiveDefendants,
		IHaveActiveTracts,
		IHaveAdLitemAttorney,
		IHaveAdLitemDefendants,
		IHaveAttorneys,
		IHaveCommonCoPlaintiffJudgmentLanguage,
		IHaveCoPlaintiffs,
		IHaveCountyClerk,
		IHaveCourtCosts,
		IHaveNotaryCounty,
		IHaveCtaTaxScheduleTracts,
		IHaveFilingCounty,
		IHaveJudgmentDate,
		IHaveLeadPlaintiffAddress,
		IHaveLiableDefendants,
		IHaveMobileHomeLien,
		IHaveNameAddress,
		IHaveParties,
		IHaveRetainReason,
		IHaveMvbaPartyNames,
		IHavePartyDisplay,
		IHavePartyAmountDue,
		IHavePublicationAndPostingCitation,
		IHaveSecondaryAttorney,
		IHaveSelectedDefendants,
		IHaveSignDate,
		IHaveSigningAttorney,
		IHaveClerkOrAttorneySignatureSelection,
		IHaveTaxMaster,
		IHaveTaxOffices,
		IHaveTaxRecordSummary,
		IHaveTitleStyling,
		IXpertdocTemplateData
	{
		public JudgmentTemplateData()
		{
			Attorneys = new List<AttorneyModelForTemplates>();
			Intervenors = new List<PartyModelForTemplates>();
			Plaintiffs = new List<PartyModelForTemplates>();
			Parties = new List<PartyModelForTemplates>();
			ActiveDefendants = new List<DefendantModelForTemplates>();
			SelectedDefendants = new List<DefendantModelForTemplates>();
			ActiveDefendantDescriptionsWithCapacity = new List<string>();
			ActiveDefendantNames = new List<string>();
			ActiveTracts = new List<TractModelForTemplates>();
			AdLitemDefendants = new List<DefendantModelForTemplates>();
			PlaintiffAmountsDue = new List<PartyAmountModelForTemplates>();
			CoPlaintiffAmountsDue = new List<PartyAmountModelForTemplates>();
			IntervenorAmountsDue = new List<PartyAmountModelForTemplates>();
			LiableDefendants = new List<DefendantModelForTemplates>();
			NonLiableDefendants = new List<DefendantModelForTemplates>();
			TaxOffices = new List<TaxOfficeModelForTemplates>();
			CtaTaxScheduleTracts = new List<TractModelForTemplates>();
			NameAddresses = new List<NameAddressModelForTemplates>();
			SelectedDefendantNames = new List<string>();
			SelectedDefendantDescriptionsWithCapacity = new List<string>();
			ActualIntervenors = new List<PartyModelForTemplates>();
			PotentialIntervenors = new List<PartyModelForTemplates>();
			Intervenors = new List<PartyModelForTemplates>();

		}

		public IList<List<NameAddressModelForTemplates>> DefendantAndAttorneysInSets => NameAddresses.InSetsOf(2, true, new NameAddressModelForTemplates()).ToList();
		public IList<List<DefendantModelForTemplates>> DefendantsInSets => ActiveDefendants.InSetsOf(2, true, new DefendantModelForTemplates()).ToList();
		public bool IsSuit { get; set; }

		public IList<DefendantModelForTemplates> ActiveDefendants { get; set; }
		public IList<string> ActiveDefendantDescriptionsWithCapacity { get; set; }
		public IList<string> ActiveDefendantNames { get; set; }
		public IReadOnlyList<TractModelForTemplates> ActiveTracts { get; set; }
		public string CombinedTaxAssessorTitles { get; set; }
		public decimal TotalMarketValue { get; set; }
		public bool HasAdLitemAttorney { get; set; }
		public AttorneyModelForTemplates AdLitemAttorney { get; set; }
		public bool HasAdLitemAppointmentDate { get; set; }
		public DateTime? AdLitemAppointmentDate { get; set; }
		public string AdLitemAttorneyFee { get; set; }
		public string CitationType { get; set; }
		public IList<DefendantModelForTemplates> AdLitemDefendants { get; set; }
		public IList<AttorneyModelForTemplates> Attorneys { get; set; }
		public bool HasJudgmentLanguage { get; set; }
		public string JudgmentLanguage { get; set; }
		public IList<string> CoPlaintiffs { get; set; }
		public ContactDetails ClerkContactDetails { get; set; }
		public string ClerkName { get; set; }
		public bool ClerkHandlesCiteByPost { get; set; }
		public string CourtCosts { get; set; }
		public bool HasCourtCosts { get; set; }
		public string TitleResearchExpenses { get; set; }
		public bool HasTitleResearchExpenses { get; set; }
		public string CourtCostsWithTitleResearchExpenses { get; set; }
		public IReadOnlyList<TractModelForTemplates> CtaTaxScheduleTracts { get; set; }
		public string FilingCounty { get; set; }
		public string CountySeat { get; set; }
		public string ExecutingOfficerName { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public string LeadPlaintiffAddress { get; set; }
		public IList<DefendantModelForTemplates> LiableDefendants { get; set; }
		public bool HasNonLiableDefendants { get; set; }
		public IList<DefendantModelForTemplates> NonLiableDefendants { get; set; }
		public IList<NameAddressModelForTemplates> NameAddresses { get; set; }
		public IList<PartyModelForTemplates> Intervenors { get; set; }
		public IList<PartyModelForTemplates> ActualIntervenors { get; set; }
		public IList<PartyModelForTemplates> PotentialIntervenors { get; set; }
		public IList<PartyModelForTemplates> MvbaIntervenors { get; set; }
		public IList<PartyModelForTemplates> Parties { get; set; }
		public IList<PartyModelForTemplates> PartiesExcludingPotentialIntervenors { get; set; }
		public IList<PartyModelForTemplates> Plaintiffs { get; set; }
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

		public string PartyType { get; set; }
		public string PartyTypeDisplayPlural { get; set; }
		public string PartyTypeWithActualIntervenorsDisplayPlural { get; set; }
		public string PartyTypeDisplaySingular { get; set; }
		public string PartyTypeWithActualIntervenorsDisplaySingular { get; set; }
		public string PartyTypeDisplayHeader { get; set; }
		public string PartyTypeWithActualIntervenorsDisplayHeader { get; set; }
		public IList<PartyAmountModelForTemplates> IntervenorAmountsDue { get; set; }
		public bool AllIntervenorsHaveTaxesDue { get; set; }
		public IList<PartyAmountModelForTemplates> PlaintiffAmountsDue { get; set; }
		public IList<PartyAmountModelForTemplates> MvbaPartyAmountsDue { get; set; }
		public IList<PartyAmountModelForTemplates> CoPlaintiffAmountsDue { get; set; }
		[JsonIgnore]

		public bool HasIntervenors => Intervenors.Any();
		public string TotalBalanceDue { get; set; }
		public string TotalBalanceDueWithoutIntervenorAmounts { get; set; }
		[JsonIgnore]

		public bool HasCoPlaintiffs => CoPlaintiffs.Any();
		public bool IsCitationByPosting { get; set; }
		public bool IrsIsAParty { get; set; }
		public bool IsCitationByPublication { get; set; }
		public string FirstPublicationDate { get; set; }
		public string NewspaperName { get; set; }
		public string SecondPublicationDate { get; set; }
		public bool HasSecondaryAttorney { get; set; }
		public AttorneyModelForTemplates SecondaryAttorney { get; set; }
		public string SignDate { get; set; }
		public string SignYear { set; get; }
		public AttorneyModelForTemplates SigningAttorney { get; set; }
		public bool HasTaxMaster { get; set; }
		public TaxMasterTemplateData TaxMasterTemplateData { get; set; }
		public IList<TaxOfficeModelForTemplates> TaxOffices { get; set; }
		public TaxRecordSummaryTemplateData TaxRecordSummaryTemplateData { get; set; }
		public TitleStylingTemplateData TitleStylingTemplateData { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public bool HasSelectedDefendants { get; set; }
		public IList<string> SelectedDefendantDescriptions { get; set; }
		public IList<string> SelectedDefendantDescriptionsWithCapacity { get; set; }
		public IList<string> SelectedDefendantNames { get; set; }
		public IList<DefendantModelForTemplates> SelectedDefendants { get; set; }
		public bool HasMobileHomeLien { get; set; }
		public string MobileHomeYearsDue { get; set; }
		public decimal MobileHomeTotalDue { get; set; }
		public IList<string> MvbaIntervenorNames { get; set; }
		public IList<string> MvbaPartyNames { get; set; }
		public IList<string> MvbaCollectingForList { get; set; }
		public IList<string> MvbaPlaintiffNames { get; set; }
		public string RetainReason { get; set; }
		public bool HasClerkSignature { get; set; }
		public string NotaryCounty { get; set; }
	}
}