using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using StructureMap;
using StructureMap.Graph;
using StructureMap.Graph.Scanning;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Common.Xpertdoc.Model;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[UsedImplicitly]public interface ITrendReportTemplateData : IXpertdocTemplate
	{
		TrendReportTemplateData templateData { set; }
	}
	[UsedImplicitly]public interface ISummaryReportTemplateData : IXpertdocTemplate
	{
		SummaryReportTemplateData templateData { set; }
	}
	[UsedImplicitly]public interface IAbstractOfJudgmentTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface IAdLitemAnswerTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface ICauseListTemplate : IXpertdocTemplate
	{
		CauseListTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ICitationTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface ICitationByPostingTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface IMilitaryServiceAffidavitTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface ICitationByPubTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface ICourtCostsJudgmentTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface IDismissalAndReleaseTemplate : IXpertdocTemplate
	{
		DismissalAndReleaseTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IDismissalTemplate : IDismissalAndReleaseTemplate
	{
	}

	[UsedImplicitly]public interface IDismissalAndDissolutionTemplate : IDismissalAndReleaseTemplate
	{
	}

	[UsedImplicitly]public interface IDWOPDismissalTemplate : IDismissalAndReleaseTemplate
	{
	}

	[UsedImplicitly]public interface ISignatureTemplate : IXpertdocTemplate
	{
		AttorneyModelForTemplates attorney { set; }
		IHaveCountyClerk countyClerk { set; }
		IHaveParties parties { set; }
		AttorneyModelForTemplates secondaryAttorney { set; }
	}

	[UsedImplicitly]public interface ILeftAlignSignatureTemplate : IXpertdocTemplate
	{
		AttorneyModelForTemplates attorney { set; }
	}

	[UsedImplicitly]public interface ILetterSignatureTemplate : IXpertdocTemplate
	{
		AttorneyModelForTemplates attorney { set; }
		string controlNumber { set; }
		string userInitials { set; }
	}

	[UsedImplicitly]public interface ISalesOfficerSignatureTemplate : IXpertdocTemplate
	{
		SalesOfficerSignatureTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IMassMailOptionsReportTemplate : IXpertdocTemplate
	{
		MassMailOptionsReportTemplateData templateData { get; set; }
	}

	[UsedImplicitly]public interface IMassMailLetterReportTemplate : IXpertdocTemplate
	{
		MassMailLetterReportTemplateData templateData { get; set; }
	}

	[UsedImplicitly]public interface ILetterTemplate : IXpertdocTemplate
	{
		LetterTemplateData templateData { get; set; }
	}

	[UsedImplicitly]public interface ICertifiedMailLogTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface ICertifiedMailCardTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IDefaultPayoutLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface INewLienHolderLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IPreSuitNewOwnerLettTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface INoticeOfTrialNTALetTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface INoticeOfTrialTALettTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface INoticeOfTrialCCLettTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface INoticeOfTrialCCNALeTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface ISuitNewOwnerLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IPayOrSetLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface ISuitDefaultPayoutLeTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IPayOrSellLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IDemandLetterTemplate : ILetterTemplate
	{
	}

	// ReSharper disable once IdentifierTypo
	[UsedImplicitly]public interface IPreSuitInquiryLetteTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface ISuitInquiryLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IMildLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IMineralLetterTemplate : ILetterTemplate
	{
	}

	[UsedImplicitly]public interface IMvbaContactTemplate : IXpertdocTemplate
	{
		MvbaContactModelForTemplates mvbaContact { set; }
	}

	[UsedImplicitly]public interface IClerkContactTemplate : IXpertdocTemplate
	{
		string districtClerkPhoneNumber { set; }
	}

	[UsedImplicitly]public interface ICaseDetailsTemplate : IXpertdocTemplate
	{
		CaseDetailsModelForTemplates caseDetails { set; }
	}

	// ReSharper disable once IdentifierTypo
	[UsedImplicitly]public interface IPersLiabilityLetterTemplate : IXpertdocTemplate
	{
		LetterDefendantModelForTemplates defendant { set; }
		LetterTemplateData templateData { set; }
	}

	// ReSharper disable once IdentifierTypo
	[UsedImplicitly]public interface INoPersLiabilityLettTemplate : IXpertdocTemplate
	{
		LetterDefendantModelForTemplates defendant { set; }
		LetterTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ILienHolderLetterTemplate : IXpertdocTemplate
	{
		LetterDefendantModelForTemplates defendant { set; }
		LetterTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IGovLienHolderLetterTemplate : IXpertdocTemplate
	{
		LetterDefendantModelForTemplates defendant { set; }
		LetterTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IJudgmentTemplate : IXpertdocTemplate
	{
		JudgmentTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ISetListTemplate : IXpertdocTemplate
	{
		SetListTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ILisPendensTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface INonsuitTemplate : IDismissalAndReleaseTemplate
	{
	}

	// ReSharper disable IdentifierTypo
	[UsedImplicitly]public interface IOrderApptAttnyAdLitTemplate : IJudgmentTemplate
		// ReSharper restore IdentifierTypo
	{
	}

	// ReSharper disable once IdentifierTypo
	[UsedImplicitly]public interface IOrderAprvAdLitemFeeTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface IOrderOfSaleTemplate : IXpertdocTemplate
	{
		OrderOfSaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ICourtTypeTemplate : IXpertdocTemplate
	{
		TitleStylingTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ISaleDetailsTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { get; set; }
		SaleTractModelForTemplates tract { set; }
	}

	[UsedImplicitly]public interface INoticeOfSaleTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface INoticeOfSaleCoverLetterTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ISheriffDeedTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IBidderAcknowledgmentTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ISheriffDeedNotaryTemplate : IXpertdocTemplate
	{
		SheriffDeedNotaryTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ISheriffReturnTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IReturnOnSaleTemplate : IXpertdocTemplate
	{
		ReturnOnSaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IDeedTemplate : IXpertdocTemplate
	{
		DeedTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IBidSheetTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ISaleRecordTemplate : IXpertdocTemplate
	{
		SaleTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IPartialDismissalTemplate : IDismissalAndReleaseTemplate
	{
	}

	[UsedImplicitly]public interface IPartialReleaseTemplate : IDismissalAndReleaseTemplate
	{
	}

	[UsedImplicitly]public interface IReleaseOfLisPendensTemplate : IDismissalAndReleaseTemplate
	{
	}

	[UsedImplicitly]public interface IReleaseOfJudgmentTemplate : IDismissalAndReleaseTemplate
	{
	}

	[UsedImplicitly]public interface INewCaseTemplate : IXpertdocTemplate
	{
		NewCaseTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ITaxWarrantTemplate : IXpertdocTemplate
	{
		TaxWarrantTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IPetitionTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]
	public interface IPetitionCoverLetterTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface IProseSeAnswerGeneralDenialTemplate : IXpertdocTemplate
	{
		MiscellaneousTemplateData templateData { get; set; }
	}
	[UsedImplicitly]public interface IWaiverOfServiceTemplate : IXpertdocTemplate
	{
		MiscellaneousTemplateData templateData { get; set; }
	}

	[UsedImplicitly]public interface ITaxWarrantApplicationTemplate : ITaxWarrantTemplate
	{
	}

	[UsedImplicitly]public interface IDisclaimerTemplate : IXpertdocTemplate
	{
		MiscellaneousTemplateData templateData { get; set; }
	}

	[UsedImplicitly]public interface ICivilCaseInfoSheetTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface IPleaOfInterventionTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface IRule106MotionOrderTemplate : INewCaseTemplate
	{
	}

	[UsedImplicitly]public interface IStatementOfEvidenceTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface IAdLitemReportTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface ITakeNothingJudgmentTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface ICertTaxAffidavitTemplate : IJudgmentTemplate
	{
	}

	[UsedImplicitly]public interface IAddressLabelTemplate : IXpertdocTemplate
	{
		AddressLabelTemplateData templateData { set; }
	}

	#region subtemplates

	[UsedImplicitly]public interface IScheduleATemplateData
	{
		IList<DefendantModelForTemplates> ActiveDefendants { get; set; }
		ContactDetails ClerkContactDetails { get; set; }
		IList<string> CoPlaintiffs { get; set; }
		bool HasCoPlaintiffs { get; }
		bool HasIntervenors { get; }
		bool HasActualIntervenors { get; }
		bool HasPotentialIntervenors { get; }
		IList<string> IntervenorNames { get; }
		IList<string> PotentialIntervenorNames { get; }
		IList<string> ActualIntervenorNames { get; }
		// ReSharper disable once IdentifierTypo
		IList<string> PlaintiffCollectingFors { get; }
		IList<string> PlaintiffNames { get; }
		TaxRecordSummaryTemplateData TaxRecordSummaryTemplateData { get; set; }
	}

	[UsedImplicitly]public interface IDefendantSvcDescTemplate : IXpertdocTemplate
	{
		DefendantModelForTemplates defendant { set; }
	}

	[UsedImplicitly]public interface ICTATaxScheduleTemplate : IXpertdocTemplate
	{
		List<PropertyTaxStatementModelForTemplates> taxStatements { set; }
	}

	[UsedImplicitly]public interface IBankruptcyTaxClaimsTemplate : IXpertdocTemplate
	{
		ClaimantModelForTemplates claimant { get; set; }
	}

	[UsedImplicitly]public interface IBankruptcySignatureTemplate : IXpertdocTemplate
	{
		BankruptcySignatureModelForTemplates templateData { get; set; }
	}

	[UsedImplicitly]public interface ITractsListTemplate : IXpertdocTemplate
	{
		List<TractModelForTemplates> tracts { set; }
	}

	[UsedImplicitly]public interface IMvbaLetterHeadTemplate : IXpertdocTemplate
	{
		ContactDetails address { get; }
		DateTime? letterDate { set; }
		string letterHeadOfficeAddress { get; }
		string name { get; }
	}

	[UsedImplicitly]public interface IMvbaLetterHeadBankruptcyTemplate : IXpertdocTemplate
	{
		ContactDetails address { get; }
		string attorneyEmail { get; }
		string attorneyName { get; }
		string attorneyPhone { get; }
		DateTime? letterDate { set; }
		string letterHeadOfficeAddress { get; }
		string letterHeadOfficeFax { get; }
		string name { get; }
	}

	[UsedImplicitly]public interface IJurisdictionTaxListTemplate : IXpertdocTemplate
	{
		IList<CoPlaintiffTaxSummaryModelForTemplates> coPlaintiffs { set; }
		IList<JurisdictionTaxSummaryModelForTemplates> jurisdictions { set; }
		string taxCalculationMonthYear { set; }
		DateTime? deadlineDate { set; }
	}

	[UsedImplicitly]public interface IJurisTaxListWithFeeTemplate : IXpertdocTemplate
	{
		List<JurisdictionTaxSummaryModelForTemplates> jurisdictions { set; }
		string taxCalculationMonthYear { set; }
	}

	[UsedImplicitly]public interface IScheduleATemplate : IXpertdocTemplate
	{
		DefendantModelForTemplates defendant { set; }
		IScheduleATemplateData templateData { set; }
	}

// ReSharper disable once InconsistentNaming
	[UsedImplicitly]public interface IDefendantSvcDesc_BdTemplate : IXpertdocTemplate
	{
		DefendantModelForTemplates defendant { set; }
	}

	[UsedImplicitly]public interface IBankruptcyTemplate : IXpertdocTemplate
	{
		BankruptcyTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IBankruptcyDocketTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyProofOfClaimTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyNoticeOfAppearanceTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyTitleTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyCertificateOfServiceTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyObjectionToPlanChapter11Template : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyClientNoticeTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyDropTaxLetterTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyDropBalanceLetterTemplate : IBankruptcyTemplate
	{
	}

	[UsedImplicitly]public interface IBankruptcyDropBalanceWithCheckLetterTemplate : IBankruptcyTemplate
	{
	}

	#endregion

	[UsedImplicitly]public interface IEnterpriseWorksheetTemplate : IXpertdocTemplate
	{
		WorksheetTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ICaseSearchResultsTemplate : IXpertdocTemplate
	{
		CaseSearchResultsTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface ISubstantialListTemplate : IXpertdocTemplate
	{
		SubstantialListTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IEnterpriseDelinquentTaxStatementTemplate : IXpertdocTemplate
	{
		DelinquentTaxStatementTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IYearTotalsTemplate : IXpertdocTemplate
	{
		YearTotalsTemplateData templateData { set; }
	}

	[UsedImplicitly]public interface IBTotalsTemplate : IXpertdocTemplate
	{
		BTotalsTemplateData templateData { set; }
	}

	public class XpertdocTemplateConvention : IRegistrationConvention
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public static void Process(Type type, Registry registry)
		{
			if (type.IsAbstract || !type.IsClass)
			{
				return;
			}

			if (type.GetInterface(nameof(IXpertdocTemplate)) is null)
			{
				return;
			}

			var expectedInterfaceName = type.Name.Replace("SuitSystem_", "I") + "Template";
			if (!expectedInterfaceName.StartsWith("I"))
			{
				expectedInterfaceName = "I" + expectedInterfaceName;
			}
			var interfaceType = type.GetInterface(expectedInterfaceName);
			if (interfaceType is null)
			{
				throw new ArgumentException("Template " + type.Name + " should implement " + expectedInterfaceName + " but does not");
			}
			registry.AddType(interfaceType, type);
		}

		public void ScanTypes(TypeSet types, Registry registry)
		{
			types.FindTypes(TypeClassification.Concretes).ForEach(type =>
			{
				Process(type, registry);
			});
		}
	}
}