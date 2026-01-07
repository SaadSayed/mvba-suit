using System;
using System.Collections.Generic;
using System.Linq;

using Newtonsoft.Json;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class TaxWarrantTemplateData :
		IHaveActiveDefendants,
		IHaveActiveTracts,
		IHaveCountyClerk,
		IHaveCourtCosts,
		IHaveCredits,
		IHaveDeputy,
		IHaveDocumentTitle,
		IHaveFileDate,
		IHaveFilingCounty,
		IHaveIssueDateTime,
		IHaveJudgmentDate,
		IHaveMvbaPartyNames,
		IHaveParties,
		IHavePartyAmountDue,
		IHavePropertyLienholders,
		IHavePropertyOwners,
		IHavePurchasers,
		IHaveSaleDate,
		IHaveSalesOfficer,
		IHaveSaleTime,
		IHaveSecondaryAttorney,
		IHaveSeizureDate,
		IHaveSelectedDefendants,
		IHaveSignDate,
		IHaveSigningAttorney,
		IHaveSubjectPremises,
		IHaveTaxCollectorTitle,
		IHaveTaxDue,
		IHaveTaxOffices,
		IHaveTaxRecordSummary,
		IHaveTitleStyling,
		IHaveDamageAmountText,
		IXpertdocTemplateData

	{
        public bool AllIntervenorsHaveTaxesDue { get; set; } = true;
        public IList<PartyAmountModelForTemplates> CoPlaintiffAmountsDue { get; set; }
		public bool HasCoPlaintiffs { get; set; }
		public string AlternateServiceMethods { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int TaxCalculationYear { get; set; }
		public decimal TotalTaxDueThirdMonth { get; set; }
		public IList<DefendantModelForTemplates> ActiveDefendants { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> ActiveDefendantNames { get; set; } = new List<string>();
        public IList<string> ActiveDefendantDescriptionsWithCapacity { get; set; } = new List<string>();
        public string CombinedTaxAssessorTitles { get; set; }
		public decimal TotalMarketValue { get; set; }
		public IReadOnlyList<TractModelForTemplates> ActiveTracts { get; set; } = new List<TractModelForTemplates>();
        public ContactDetails ClerkContactDetails { get; set; }
		public string ClerkName { get; set; }
		public bool ClerkHandlesCiteByPost { get; set; }
		public string CourtCosts { get; set; }
		public bool HasCourtCosts { get; set; }
		public bool HasCredits { get; set; }
		public string Credits { get; set; }
		public string TitleResearchExpenses { get; set; }
		public bool HasTitleResearchExpenses { get; set; }
		public string CourtCostsWithTitleResearchExpenses { get; set; }
		public string DeputyName { get; set; }
		public bool HasDeputy { get; set; }
		public string DocumentTitle { get; set; }
		public DateTime? FileDate { get; set; }
		public string FilingCounty { get; set; }
		public string CountySeat { get; set; }
		public string ExecutingOfficerName { get; set; }
		public string IssueDate { get; set; }
		public string IssueTime { get; set; }
		public IList<string> MvbaIntervenorNames { get; set; } = new List<string>();
        public IList<string> MvbaPartyNames { get; set; } = new List<string>();
        public IList<string> MvbaCollectingForList { get; set; }
		public IList<string> MvbaPlaintiffNames { get; set; }
		public bool IsSuit { get; set; }
		public IList<PartyAmountModelForTemplates> IntervenorAmountsDue { get; set; }
		public IList<PartyAmountModelForTemplates> PlaintiffAmountsDue { get; set; }
		public string TotalBalanceDue { get; set; }
		public string TotalBalanceDueWithoutIntervenorAmounts { get; set; }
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
		public IList<DefendantModelForTemplates> PropertyLienholders { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> PropertyLienholdersNames { get; set; } = new List<string>();
        public IList<DefendantDescriptionModelForTaxWarrantTemplates> PropertyLienholdersDescriptionsWithCapacity { get; set; } = new List<DefendantDescriptionModelForTaxWarrantTemplates>();
        public bool HasPropertyLienholders { get; set; }
		public IList<DefendantModelForTemplates> PropertyOwners { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> PropertyOwnersNames { get; set; } = new List<string>();
        public IList<DefendantDescriptionModelForTaxWarrantTemplates> PropertyOwnersDescriptionsWithCapacity { get; set; } = new List<DefendantDescriptionModelForTaxWarrantTemplates>();
        public bool HasPropertyOwners { get; set; }
		public IList<DefendantModelForTemplates> Purchasers { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> PurchasersNames { get; set; } = new List<string>();
        public IList<DefendantDescriptionModelForTaxWarrantTemplates> PurchasersDescriptionsWithCapacity { get; set; } = new List<DefendantDescriptionModelForTaxWarrantTemplates>();
        public bool HasPurchaser { get; set; }
		public string SaleDate { get; set; }
		public string ShortSaleDate { get; set; }
		public string SalesOfficer { get; set; }
		public string SalesOfficerName { get; set; }
		public ContactDetails SalesOfficerAddress { get; set; }
		public bool HasSaleTime { get; set; }
		public string SaleTime { get; set; }
		public string SeizureDate { get; set; }
		public bool HasSelectedDefendants { get; set; }
		public IList<string> SelectedDefendantNames { get; set; }
		public IList<DefendantModelForTemplates> SelectedDefendants { get; set; } = new List<DefendantModelForTemplates>();
        public IList<string> SelectedDefendantDescriptions { get; set; }
		public IList<string> SelectedDefendantDescriptionsWithCapacity { get; set; }
		public string SignDate { get; set; }
		public string SignYear { set; get; }
		public AttorneyModelForTemplates SigningAttorney { get; set; }
		public string SubjectPremises { get; set; }
		public string TaxCollectorTitle { get; set; }
		public decimal TotalBaseTaxDue { get; set; }
		public decimal TotalTaxDue { get; set; }
		public decimal TotalTaxDueNext { get; set; }
		public IList<TaxOfficeModelForTemplates> TaxOffices { get; set; } = new List<TaxOfficeModelForTemplates>();
        public TaxRecordSummaryTemplateData TaxRecordSummaryTemplateData { get; set; }
		public TitleStylingTemplateData TitleStylingTemplateData { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public bool HasSecondaryAttorney { get; set; }
		public AttorneyModelForTemplates SecondaryAttorney { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public string DamageAmountText { get; set; }
		public bool HasDamageAmountText { get; set; }
	}
}