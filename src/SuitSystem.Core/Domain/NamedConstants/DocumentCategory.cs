using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class DocumentCategory : NamedConstant<DocumentCategory>
	{
		public static readonly DocumentCategory BankruptcyClaims = new DocumentCategory("bankruptcyclaimsdocumenttype", "Claims", true, false, false, 11, true);
		public static readonly DocumentCategory BankruptcyClientLetters = new DocumentCategory("bankruptcyclientlettersdocumenttype", "Client Letters", true, false, false, 12, false);
		public static readonly DocumentCategory BankruptcyDockets = new DocumentCategory("bankruptcydockettype", "Bankruptcy Dockets", true, false, false, -100, false);
		public static readonly DocumentCategory BankruptcyObjectionsAndMotions = new DocumentCategory("bankruptcyobjectionsandmotionsdocumenttype", "Objections And Motions", true, false, false, 13, false);
		public static readonly DocumentCategory CauseList = new DocumentCategory("causelistdocumenttype", "Cause List", true, false, true, 10, false);
		public static readonly DocumentCategory CertifiedMail = new DocumentCategory("certifiedmailtype", "Certified Mail", false, false, true, 9, true);
		public static readonly DocumentCategory DismissalsAndReleases = new DocumentCategory("dismissalandreleasedocumenttype", "Dismissals And Releases", true, true, true, 4, true);
		public static readonly DocumentCategory Judgments = new DocumentCategory("judgmentdocumenttype", "Judgment", true, true, true, 1, true);
		public static readonly DocumentCategory Miscellaneous = new DocumentCategory("miscellaneousdocumenttype", "Miscellaneous", true, false, true, 5, true);
		[DefaultKey]
		public static readonly DocumentCategory NewCases = new DocumentCategory("newcasedocumenttype", "New Case", true, true, true, 0, true);
		public static readonly DocumentCategory None = new DocumentCategory("none", "None", false, false, true, int.MinValue, false);
		public static readonly DocumentCategory NoticeOfTrial = new DocumentCategory("noticeoftrialtype", "Notice of Trial", true, false, true, 8, true);
		public static readonly DocumentCategory PreSuitLetters = new DocumentCategory("presuitlettertype", "Pre-suit Letter", false, false, true, 6, false);
		public static readonly DocumentCategory Sales = new DocumentCategory("saledocumenttype", "Sale", true, true, true, 3, false);
		public static readonly DocumentCategory SetList = new DocumentCategory("setlistdocumenttype", "Set List", true, false, true, 2, false);
		public static readonly DocumentCategory EFileTexas = new DocumentCategory("efiletexasdocumenttype", "Tex File", false, false, false, -200, false);
		public static readonly DocumentCategory SuitLetters = new DocumentCategory("suitlettertype", "Suit Letter", true, false, true, 7, false);
		public static readonly DocumentCategory TaxWarrants = new DocumentCategory("taxwarrantdocumenttype", "Tax Warrant", true, false, true, 14, false);

		private DocumentCategory(string key, string description, bool includeSuitFees, bool canGenerateAll, bool canGenerateFromWorkingSet, int dataTabId, bool enableConditionalSelection)
		{
			Description = description;
			IncludeSuitFees = includeSuitFees;
			CanGenerateAll = canGenerateAll;
			CanGenerateFromWorkingSet = canGenerateFromWorkingSet;
			DataTabId = dataTabId;
			EnableConditionalSelection = enableConditionalSelection;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool CanGenerateAll { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public bool CanGenerateFromWorkingSet { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DataTabId { get; }
		public bool EnableConditionalSelection { get; }
		public string Description { get; }

		public IEnumerable<DocumentType> DisplayDocuments
		{
			get
			{
				if (this == CertifiedMail)
				{
					return Documents.Where(x => x.DependsOn is null).Where(x => x.DisplayOrderNumber > 0);
				}
				if (this == Judgments)
				{
					return Documents.Where(x => x != DocumentType.CourtCostsJudgment && x != DocumentType.TakeNothingJudgment);
				}
				return this == NoticeOfTrial ? Documents.Where(x => x != DocumentType.SuitNoticeOfTrialCourtCostsNoAmountsLetter && x != DocumentType.SuitNoticeOfTrialCourtCostsWithAmountsLetter) : Documents;
			}
		}
		public IEnumerable<DocumentType> Documents
		{
			get { return DocumentType.GetAll().Where(x => x.Category == this).OrderBy(x => x.DisplayOrderNumber); }
		}
		public bool IncludeSuitFees { get; }

		public static DocumentCategory GetDocumentCategory(Case @case)
		{
			return GetDocumentCategory(WorkingSetType.Normal, @case);
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public static DocumentCategory GetDocumentCategory(WorkingSetType workingSetType, Case @case)
		{
			return workingSetType == WorkingSetType.Setting ? Judgments : @case is null || @case.SuitType != SuitType.TaxWarrant ? NewCases : TaxWarrants;
		}
	}
}