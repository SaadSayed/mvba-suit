using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class BankruptcyCaseEventCategoryType : NamedConstant<BankruptcyCaseEventCategoryType>
    {

        public static readonly BankruptcyCaseEventCategoryType AccountsAndTracts = new BankruptcyCaseEventCategoryType("accounts-and-tracts", "Accounts/Tracts");
        public static readonly BankruptcyCaseEventCategoryType CaseStatus = new BankruptcyCaseEventCategoryType("case-status", "Case Status");
        public static readonly BankruptcyCaseEventCategoryType Claimants = new BankruptcyCaseEventCategoryType("claimants", "Claimants");
        public static readonly BankruptcyCaseEventCategoryType Comments = new BankruptcyCaseEventCategoryType("comments", "Comments");
        public static readonly BankruptcyCaseEventCategoryType Documents = new BankruptcyCaseEventCategoryType("documents", "Documents");
        public static readonly BankruptcyCaseEventCategoryType Files = new BankruptcyCaseEventCategoryType("files", "Files");
        public static readonly BankruptcyCaseEventCategoryType LinkedSuits = new BankruptcyCaseEventCategoryType("linked-suits", "Linked Suits");
        private BankruptcyCaseEventCategoryType(string key, string description)
        {
            Description = description;
            Add(key, this);
        }

        public string Description { get; set; }
    }

    public class BankruptcyCaseEventType : NamedConstant<BankruptcyCaseEventType>
	{
		public static readonly BankruptcyCaseEventType ChapterChanged = new BankruptcyCaseEventType("chapterchanged", "Case Converted", BankruptcyCaseEventCategoryType.CaseStatus, "Case Converted", "Case Converted", 2, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType ClaimantEvent = new BankruptcyCaseEventType("clientactivity", "Claimant Updated", BankruptcyCaseEventCategoryType.Claimants, "Claimant Updated", "Claimant Updated", 3, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType Comment = new BankruptcyCaseEventType("comment", "Comment", BankruptcyCaseEventCategoryType.Comments, "Comment", "Suits Searched", 4, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType SuitsSearched = new BankruptcyCaseEventType("suitssearched", "Suits Searched", BankruptcyCaseEventCategoryType.LinkedSuits, "Suits Searched", "Suits Searched", 13, EventStatusType.Minimal, true);
		public static readonly BankruptcyCaseEventType DocumentCreated = new BankruptcyCaseEventType("documentcreated", "Document Created", BankruptcyCaseEventCategoryType.Documents, "{0} Created", "{0} Created", 1, EventStatusType.Minimal, true);
		public static readonly BankruptcyCaseEventType PropertyAdded = new BankruptcyCaseEventType("propertyadded", "Property Account Added", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Property Account: {0} added", "Property Account added to Bankruptcy", 6, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType PropertyDeactivated = new BankruptcyCaseEventType("propertydeactivated", "Property Account Deactivated", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Property Account: {0} deactivated", "Property Account deactivated in Bankruptcy", 6, EventStatusType.Minimal);
		// ReSharper disable once StringLiteralTypo
		public static readonly BankruptcyCaseEventType PropertyReactivated = new BankruptcyCaseEventType("propertyreactiavted", "Property Account Reactivated", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Property Account: {0} reactivated", "Property Account reactivated in Bankruptcy", 7, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType PropertyRemoved = new BankruptcyCaseEventType("propertyremoved", "Property Account Removed", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Property Account: {0} removed", "Property Account removed from Bankruptcy", 5, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType TractAdded = new BankruptcyCaseEventType("tractadded", "Tract Added", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Tract: {0} added", "Tract added to Bankruptcy", 6, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType TractDeactivated = new BankruptcyCaseEventType("tractdeactivated", "Tract Deactivated", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Tract: {0} deactivated", "Tract deactivated in Bankruptcy", 6, EventStatusType.Minimal);
		// ReSharper disable once StringLiteralTypo
		public static readonly BankruptcyCaseEventType TractReactivated = new BankruptcyCaseEventType("tractreactiavted", "Tract Reactivated", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Tract: {0} reactivated", "Tract reactivated in Bankruptcy", 7, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType TractRemoved = new BankruptcyCaseEventType("tractremoved", "Tract Removed", BankruptcyCaseEventCategoryType.AccountsAndTracts, "Tract: {0} removed", "Tract removed from Bankruptcy", 5, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType CaseDeleted = new BankruptcyCaseEventType("caseremoved", "Case Removed", BankruptcyCaseEventCategoryType.CaseStatus, "Case: {0} deleted", "Bankruptcy Case {0} was deleted", 4, EventStatusType.Minimal);
		[DefaultKey]
		public static readonly BankruptcyCaseEventType StatusChanged = new BankruptcyCaseEventType("statuschanged", "Status Changed", BankruptcyCaseEventCategoryType.CaseStatus, "Status Changed", "Status Changed", 0, EventStatusType.Status);

		public static readonly BankruptcyCaseEventType SuitFlagRemoved = new BankruptcyCaseEventType("suitflagremoved", "Suit Flag Removed", BankruptcyCaseEventCategoryType.LinkedSuits, "Suit Flag Removed", "Suit Flag Removed", 9, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType SuitFlagged = new BankruptcyCaseEventType("suitflagged", "Suit Flagged", BankruptcyCaseEventCategoryType.LinkedSuits, "Suit Flagged", "Suit Flagged", 8, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType FileUpload = new BankruptcyCaseEventType("fileupload", "File Uploaded", BankruptcyCaseEventCategoryType.Files, "File Uploaded", "File Uploaded", 10, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType FileDelete = new BankruptcyCaseEventType("filedelete", "File Deleted", BankruptcyCaseEventCategoryType.Files, "File Deleted", "File Deleted", 11, EventStatusType.Minimal);
		public static readonly BankruptcyCaseEventType FileEdit = new BankruptcyCaseEventType("fileedit", "File Edited", BankruptcyCaseEventCategoryType.Files, "File Edited", "File Edited", 12, EventStatusType.Minimal);

		private BankruptcyCaseEventType(string key, string description, BankruptcyCaseEventCategoryType eventCategory, string format, string lastActionMessageFormat, int displayOrder, EventStatusType status, bool rollUp = false)
		{
			Description = description;
			EventCategory = eventCategory;
			Format = format;
			LastActionMessageFormat = lastActionMessageFormat;
			DisplayOrderNumber = displayOrder;
			Status = status;
			RollUp = rollUp;
			Add(key, this);
		}

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
		// ReSharper disable once MemberCanBePrivate.Global
		public string Format { get; }
		public BankruptcyCaseEventCategoryType EventCategory { get; }
		public string LastActionMessageFormat { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public EventStatusType Status { get; }
		public bool RollUp { get; }

		public string GetBankruptcyCaseEventDescription(BankruptcyCaseEvent bankruptcyCaseEvent)
		{
			var format = bankruptcyCaseEvent.Document.Description;
			var details = bankruptcyCaseEvent.Details == "rollup" ? "" : bankruptcyCaseEvent.Details;
			if (bankruptcyCaseEvent.Document == DocumentType.ProofOfClaim && !string.IsNullOrEmpty(details))
			{
				format = $"{details} {bankruptcyCaseEvent.Document.Description}";
			}
			else if (bankruptcyCaseEvent.Event == PropertyAdded || bankruptcyCaseEvent.Event == PropertyRemoved || bankruptcyCaseEvent.Event == PropertyReactivated || bankruptcyCaseEvent.Event == PropertyDeactivated
				|| bankruptcyCaseEvent.Event == TractAdded || bankruptcyCaseEvent.Event == TractRemoved || bankruptcyCaseEvent.Event == TractReactivated || bankruptcyCaseEvent.Event == TractDeactivated)
			{
				format = details;
			}
			return string.Format(Format, format);
		}

		public string GetLastActionMessage(BankruptcyCaseEvent bankruptcyCaseEvent)
		{
			var format = bankruptcyCaseEvent.Document.Description;
			if (bankruptcyCaseEvent.Document == DocumentType.ProofOfClaim && !string.IsNullOrEmpty(bankruptcyCaseEvent.Details))
			{
				format = $"{bankruptcyCaseEvent.Details} {bankruptcyCaseEvent.Document.Description}";
			}
			return string.Format(LastActionMessageFormat, format);
		}
	}
}