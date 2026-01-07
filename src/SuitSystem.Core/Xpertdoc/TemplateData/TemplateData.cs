using System;
using System.Collections.Generic;
using System.Diagnostics;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	public class SelectedData
	{
		[DebuggerStepThrough]
		public SelectedData()
		{
			Claimants = new List<Claimant>();
			ClaimantTracts = new List<BankruptcyTract>();
		}

		public BankruptcyCase BankruptcyCase { get; set; }
		public Case Case { get; set; }
		public IReadOnlyList<CaseAttorney> CaseAttorneys { get; set; }
		public Claimant Claimant { get; set; }
		public IReadOnlyList<BankruptcyTract> ClaimantTracts { get; set; }
		public IReadOnlyList<Claimant> Claimants { get; set; }
		public IReadOnlyList<Defendant> Defendants { get; set; }
		public IReadOnlyList<Defendant> DefendantsForWaiverOfService { get; set; }
		public DocumentType DocumentType { get; set; }
		public bool GenerateAll { get; set; }
		public Sale Sale { get; set; }
		public string TaxYears { get; set; }
		public IReadOnlyList<Tract> Tracts { get; set; }
		public string Reason { get; set; }
		public decimal Credits { get; set; }
		public CaseAttorneyLookup CaseAttorneyLookup { get; set; }
	}

	public class TemplateData : IHaveCreatedBy
	{
		private Month _taxCalculationMonth;

		[DebuggerStepThrough]
		public TemplateData()
		{
			DefendantAttorneys = new List<string>();
			NonMvbaClientAttorneys = new List<string>();
			DocumentTypes = new List<DocumentType>();
			DocumentGenerationStepResults = new List<DocumentGenerationStepResult>();
			IncludeCoverLetter = true;
		}

		public string AbstractOfJudgmentRecordingInformation { get; set; }

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string AdLitemAttorney { get; set; }
		public string AlternateServiceMethods { get; set; }
		public string CauseListControlNumber { get; set; }
		public decimal? CheckAmount { get; set; }
		public string CheckNumber { get; set; }
		public string ClaimClass { get; set; }
		public DateTime CreateDate { get; set; }
		public DateTime? EventDate { get; set; }
		public bool IncludeAccountNumbers { get; set; }
		public bool CreateTaxStatement { get; set; }
		public User CreatedBy { get; set; }
		public List<string> DefendantAttorneys { get; set; }
		public string DeputySaleOfficer { get; set; }
		public DocumentCategory DocumentCategory { get; set; }
		public IList<DocumentGenerationStepResult> DocumentGenerationStepResults { get; set; }
		public List<DocumentType> DocumentTypes { get; set; }
		public DateTime? FileDate { get; set; }
		public County FilingCounty { get; set; }
		public DateTime? FirstPublicationDate { get; set; }
		public bool GenerateCertificateOfService { get; set; }
		public bool GenerateWithoutDocument { get; set; }
		public bool Include34015Paragraph { get; set; }
		public bool IncludeSignature { get; set; }
		public bool IsAmendedProofOfClaim { get; set; }
		public bool IncludeAdequateProtectionLanguage { get; set; }
		public int? IssueDay { get; set; }
		public string IssueMonth { get; set; }
		public string IssueTime { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int? IssueYear { get; set; }
		public DateTime? JudgmentDate { get; set; }
		public DateTime? AdLitemAppointmentDate { get; set; }
		public DateTime? LetterDate { get; set; }
		public string LisPendensRecordingInformation { get; set; }
		public string ClerkOrAttorneySignatureSelection { get; set; }
		public Newspaper Newspaper { get; set; }
		public List<string> NonMvbaClientAttorneys { get; set; }
		public string NotaryCounty { get; set; }
		public int PetitionAmendNumber { get; set; }
		public int InterventionAmendNumber { get; set; }
		public string PlanTitle { get; set; }
		[TrimmedValueMaxLength(75)]
		public string Reference { get; set; }
		public int? ReturnDay { get; set; }
		public string ReturnMonth { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int? ReturnYear { get; set; }
		public Sale Sale { get; set; }
		public int? SaleDay { get; set; }
		public string SaleMonth { get; set; }
		public LawOfficer SaleOfficer { get; set; }
		public string SaleTime { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int? SaleYear { get; set; }
		public DateTime? SecondPublicationDate { get; set; }
		public Attorney SecondaryAttorney { get; set; }
		public int? SeizureDay { get; set; }
		public string SeizureMonth { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int? SeizureYear { get; set; }
		[RequiresNonNullValueForPersistence]
		public DateTime? SetDate { get; set; }
		[RequiresNonNullValueForPersistence]
		public string SetTime { get; set; }
		public int? SignDay { get; set; }
		public string SignMonth { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int? SignYear { get; set; }
		[RequiresNonNullValueForPersistence]
        [CanBeNull]
		public Attorney SigningAttorney { get; set; }
		public string SubjectPremises { get; set; }

		public Month TaxCalculationMonth
		{
			get => _taxCalculationMonth ?? new Month(0, "?");
			set => _taxCalculationMonth = value;
		}
		public string TaxCalculationMonthYear
		{
			get
			{
				if (TaxCalculationMonth is null || TaxCalculationMonth.MonthNumber < 1 || TaxCalculationMonth.MonthNumber > 12)
				{
					return TaxCalculationYear.ToString();
				}
				return $"{TaxCalculationMonth.MonthNumber:00}/{TaxCalculationYear}";
			}
		}
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int TaxCalculationYear { get; set; }
		[TrimmedValueMaxLength(4)]
		[RequiresValueInRangeForPersistence(Constants.Years.MinDateYear, Constants.Years.MaxDateYear)]
		public int? TaxYearToBeExcluded { get; set; }
		public string TaxYears { get; set; }
		public DateTime? ThirdPublicationDate { get; set; }
		public StateCourt TrialCourt { get; set; }
		public CourtType TrialCourtType { get; set; }
		public bool UseBlankForFileDate { get; set; }
		public WorkingSet WorkingSet { get; set; }
		public SettingLocationType SettingLocationType { get; set; }
		public string OtherLocation { get; set; }
		public DateTime? DeadlineDate { get; set; }
		public bool IncludeCoverLetter { get; set; }
		public IList<int> InterventionAmendNumbers { get; set; }
		public IList<int> PetitionAmendNumbers { get; set; }
		public string DocumentSelectionType { get; set; }
	}

	public interface IHaveCreatedBy
	{
		User CreatedBy { get; set; }
	}
}