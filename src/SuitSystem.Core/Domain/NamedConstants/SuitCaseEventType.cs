using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class SuitCaseEventType : NamedConstant<SuitCaseEventType>
	{
		public static readonly SuitCaseEventType AddedToSetting = new SuitCaseEventType(
			"addedtosetting", "Added To Setting", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType BankruptcyAdded = new SuitCaseEventType(
			"bankruptcyadded", "Bankruptcy Added", EventCategoryType.All, 2, 100, EventStatusType.Minimal, TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType BankruptcyRemoved = new SuitCaseEventType(
			"bankruptcyremoved", "Bankruptcy Removed", EventCategoryType.All, 3, 100, EventStatusType.Minimal, TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType BankruptciesSearched = new SuitCaseEventType(
			"bankruptciessearched", "Bankruptcies Searched", EventCategoryType.Comments, 14, 100, EventStatusType.Minimal, TaxRecordSource.TractTaxRecordsSourceOnly);

		[DefaultKey]
		public static readonly SuitCaseEventType CaseCreated = new SuitCaseEventType(
			"casecreated", "Case Created", EventCategoryType.CaseEvents, 0, 100, EventStatusType.Status,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType CaseDismissed = new SuitCaseEventType(
			"casedismissed", "Case Dismissed", EventCategoryType.CaseEvents, 5, 7, EventStatusType.Status,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType CaseReactivated = new SuitCaseEventType(
			"casereactivated", "Case Reactivated", EventCategoryType.CaseEvents, 9, 100, EventStatusType.Status,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType Comment = new SuitCaseEventType(
			"comment", "Comment", EventCategoryType.Comments, 3, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly, false);

		public static readonly SuitCaseEventType CourtCostsJudgmentTaken = new SuitCaseEventType(
			"courtcostsjudgmenttaken", "Court Costs Judgment Taken", EventCategoryType.CaseEvents, 6, 4, EventStatusType.Status,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType DefendantComment = new SuitCaseEventType(
			"defendantcomment", "Comment on defendant", EventCategoryType.Comments, 3, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly, false);

		public static readonly SuitCaseEventType DefendantDismissed = new SuitCaseEventType(
			"defendantdismissed", "Defendant Dismissed", EventCategoryType.All, 5, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType DefendantReleased = new SuitCaseEventType(
			"defendantreleased", "Defendant Released", EventCategoryType.All, 8, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType DocumentCreated = new SuitCaseEventType(
			"documentcreated", "Created", EventCategoryType.Documents, 1, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType JudgmentReleased = new SuitCaseEventType(
			"judgmentreleased", "Judgment Released", EventCategoryType.CaseEvents, 8, 9, EventStatusType.Status,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType JudgmentRemoved = new SuitCaseEventType(
			"judgmentremoved", "Judgment Removed", EventCategoryType.CaseEvents, 8, 100, EventStatusType.Status,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType JudgmentTaken = new SuitCaseEventType(
			"judgmenttaken", "Judgment Taken", EventCategoryType.CaseEvents, 6, 3, EventStatusType.Status,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType RemovedFromSetting = new SuitCaseEventType(
			"removedfromsetting", "Removed From Setting", EventCategoryType.All, 11, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType SuitFiled = new SuitCaseEventType(
			"suitfiled", "Suit Filed", EventCategoryType.CaseEvents, 4, 1, EventStatusType.Status,
			TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType CaseAlertAdded = new SuitCaseEventType(
			"casealertadded", "Case Alert Added", EventCategoryType.CaseEvents, 12, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType CaseAlertChanged = new SuitCaseEventType(
			"casealertchanged", "Case Alert Changed", EventCategoryType.CaseEvents, 12, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType CaseAlertRemoved = new SuitCaseEventType(
			"casealertremoved", "Case Alert Removed", EventCategoryType.CaseEvents, 12, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType CauseNumberChanged = new SuitCaseEventType(
			"causenumberchanged", "Cause Number Changed", EventCategoryType.CaseEvents, 12, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType CauseNumberAdded = new SuitCaseEventType(
			"causenumberadded", "Cause Number Added", EventCategoryType.CaseEvents, 12, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType CauseNumberRemoved = new SuitCaseEventType(
			"causenumberremoved", "Cause Number Removed", EventCategoryType.CaseEvents, 12, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType SuitRemoved = new SuitCaseEventType(
			"suitremoved", "Suit Removed", EventCategoryType.CaseEvents, 5, 100, EventStatusType.Status,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType SuitTypeChanged = new SuitCaseEventType(
			"suittypechanged", "Type Changed", EventCategoryType.CaseEvents, 2, 100, EventStatusType.Minimal, TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType TakeNothingJudgmentTaken = new SuitCaseEventType(
			"takenothingjudgmenttaken", "Take Nothing Judgment Taken", EventCategoryType.CaseEvents, 6, 5, EventStatusType.Status,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType TractAddedToSale = new SuitCaseEventType(
			"tractaddedtosale", "Tract Added to Sale", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType TractDismissed = new SuitCaseEventType(
			"tractdismissed", "Tract Dismissed", EventCategoryType.All, 5, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType TractReleased = new SuitCaseEventType(
			"tractreleased", "Tract Released", EventCategoryType.All, 8, 100, EventStatusType.Minimal,
			TaxRecordSource.TractTaxRecordsSourceOnly);

		public static readonly SuitCaseEventType TractRemovedFromSale = new SuitCaseEventType(
			"tractremovedfromsale", "Tract Removed from Sale", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType TractReactivatedInSale = new SuitCaseEventType(
			"tractreactivatedinsale", "Tract Reactivated in Sale", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

        public static readonly SuitCaseEventType TractSoldInSale = new SuitCaseEventType(
			"tractsoldinsale", "Tract Sold in Sale", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

        public static readonly SuitCaseEventType TractBidInTrustInSale = new SuitCaseEventType(
			"tractbidintrustinsale", "Tract Bid in Trust in Sale", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

        public static readonly SuitCaseEventType TractSalePending = new SuitCaseEventType(
			"tractsalependinginsale", "Tract Sale Pending in Sale", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType TractWithdrawnFromSale = new SuitCaseEventType(
			"tractwithdrawnfromsale", "Tract Withdrawn from Sale", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType WithdrawnFromSetting = new SuitCaseEventType(
			"withdrawnfromsetting", "Withdrawn from Setting", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

        public static readonly SuitCaseEventType ReinstatedInSetting = new SuitCaseEventType(
			"reinstatedinsetting", "Reinstated in Setting", EventCategoryType.All, 7, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType FileUpload = new SuitCaseEventType(
			"fileupload", "File UploadFile", EventCategoryType.All, 11, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType FileDelete = new SuitCaseEventType(
			"filedelete", "File Delete", EventCategoryType.All, 12, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		public static readonly SuitCaseEventType FileEdit = new SuitCaseEventType(
			"fileedit", "File Edit", EventCategoryType.All, 13, 100, EventStatusType.Minimal,
			TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);
        
        public static readonly SuitCaseEventType TractAddedToCase = new SuitCaseEventType(
            "tractaddedtocase", "Tract Added to Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType TractPropertyAccountAddedToCase = new SuitCaseEventType(
            "tractpropertyaccountaddedtocase", "Property Account Added to Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType TractRemovedFromCase = new SuitCaseEventType(
            "tractremovedfromcase", "Tract Removed from Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType TractPropertyAccountRemovedFromCase = new SuitCaseEventType(
            "tractpropertyaccountremovedfromcase", "Property Account Removed from Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.TractTaxRecordsSourceOnly);

        public static readonly SuitCaseEventType TractDeactivatedInCase = new SuitCaseEventType(
            "tractdeactivatedincase", "Tract Deactivated in Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

        public static readonly SuitCaseEventType TractPropertyAccountDeactivatedInCase = new SuitCaseEventType(
            "tractpropertyaccountdeactivatedincase", "Property Account Deactivated in Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

        public static readonly SuitCaseEventType TractReactivatedInCase = new SuitCaseEventType(
            "tractreactivatedincase", "Tract Reactivated in Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

        public static readonly SuitCaseEventType TractPropertyAccountReactivatedInCase = new SuitCaseEventType(
            "tractpropertyaccountreactivatedincase", "Property Account Reactivated in Case", EventCategoryType.All, 10, 100, EventStatusType.Minimal,
            TaxRecordSource.JudgmentTaxRecordsSourceWithFallBackToTractTaxRecordsSource);

		private SuitCaseEventType(string key, string description, EventCategoryType eventCategory, int displayOrderNumber, int statisticDisplayOrderNumber, EventStatusType status, TaxRecordSource taxRecordSource, bool rollUp = true)
		{
			Description = description;
			EventCategory = eventCategory;
			DisplayOrderNumber = displayOrderNumber;
			StatisticDisplayOrderNumber = statisticDisplayOrderNumber;
			Status = status;
			TaxRecordSource = taxRecordSource;
			RollUp = rollUp;
			Add(key, this);
		}

		public string Description { get; }
		public EventCategoryType EventCategory { get; }
		public int DisplayOrderNumber { get; }
		public int StatisticDisplayOrderNumber { get; }
		public EventStatusType Status { get; }
		public TaxRecordSource TaxRecordSource { get; }
		public bool RollUp { get; }

		public string GetCaseEventDescription()
		{
			return GetCaseEventDescription(DocumentType.None, null, SuitType.Suit, null);
		}

		public string GetCaseEventDescription([NotNull] DocumentType documentType, [CanBeNull] string letterType, [NotNull] SuitType suitType, [CanBeNull] JudgmentType judgmentType, bool forSummaryStatistics = false)
		{
			string description;
			if (this == DocumentCreated)
			{
				var specific = documentType.Description;
				if (!string.IsNullOrEmpty(letterType))
				{
					specific += $" ({letterType})";
				}
				else if (documentType == DocumentType.SuitInquiryLetter)
				{
					specific += " (Suit)";
				}
				else if (documentType == DocumentType.PreSuitInquiryLetter || documentType.Category == DocumentCategory.PreSuitLetters)
				{
					specific += " (Pre-suit)";
				}
				description = $"{specific} {Description}";
			}
			else if (this == CaseDismissed)
			{
				if (documentType == DocumentType.MotionForDismissalCostsPaid ||
				    documentType == DocumentType.None ||
				    forSummaryStatistics)
				{
					description = Description;
				}
				else if (documentType == DocumentType.DismissalForWantOfProsecution)
				{
					description = $"{Description} - DWOP";
				}
				else if (documentType == DocumentType.Nonsuit)
				{
					description = $"{Description} - Nonsuit";
				}
				else
				{
					description = $"{Description} - {documentType.Description}";
				}
			}
			else if (this == JudgmentTaken && !(judgmentType is null))
			{
				description = judgmentType.CaseEventType.Description;
			}
			else
			{
				description = Description;
			}

			if (documentType != DocumentType.PleaOfIntervention)
			{
				if (suitType == SuitType.Intervention || suitType == SuitType.TaxWarrant)
				{
					description += " - " + suitType.Description;
				}
			}
			return description;
		}

		public static bool LastActionEventsForNewlyAddedTractToCase(SuitCaseEventType eventType)
		{
			return eventType == CaseCreated || eventType == CaseDismissed || eventType == CaseReactivated || eventType == SuitFiled || eventType == SuitRemoved;
		}

		public override string ToString()
		{
			return Description;
		}
	}
}