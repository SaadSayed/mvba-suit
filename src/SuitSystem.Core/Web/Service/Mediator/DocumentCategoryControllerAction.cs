using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Service.Mediator
{
    public class DocumentCategoryControllerAction : NamedConstant<DocumentCategoryControllerAction>
    {
        public static DocumentCategoryControllerAction BankruptcyClaims = new DocumentCategoryControllerAction(DocumentCategory.BankruptcyClaims.Key, "/BankruptcyDocumentGeneration/Edit", "/BankruptcyDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction BankruptcyClientLetters = new DocumentCategoryControllerAction(DocumentCategory.BankruptcyClientLetters.Key, "/BankruptcyDocumentGeneration/Edit", "/BankruptcyDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction BankruptcyObjectionsAndMotions = new DocumentCategoryControllerAction(DocumentCategory.BankruptcyObjectionsAndMotions.Key, "/BankruptcyDocumentGeneration/Edit", "/BankruptcyDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction CertifiedMail = new DocumentCategoryControllerAction(DocumentCategory.CertifiedMail.Key, "/CertifiedMailDocumentGeneration/Edit", "/CertifiedMailDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction Sales = new DocumentCategoryControllerAction(DocumentCategory.Sales.Key, "SaleDocumentGeneration/Edit", "SaleDocumentGeneration/Generate2");
        public static DocumentCategoryControllerAction Judgments = new DocumentCategoryControllerAction(DocumentCategory.Judgments.Key, "JudgmentDocumentGeneration/Edit", "JudgmentDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction SetList = new DocumentCategoryControllerAction(DocumentCategory.SetList.Key, "SetListDocumentGeneration/Edit", "SetListDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction NoticeOfTrial = new DocumentCategoryControllerAction(DocumentCategory.NoticeOfTrial.Key, "NoticeOfTrialDocumentGeneration/Edit", "NoticeOfTrialDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction CauseList = new DocumentCategoryControllerAction(DocumentCategory.CauseList.Key, "CauseListDocumentGeneration/Edit", "CauseListDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction NewCase = new DocumentCategoryControllerAction(DocumentCategory.NewCases.Key, "NewCaseDocumentGeneration/Edit", "NewCaseDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction DismissalsAndReleases = new DocumentCategoryControllerAction(DocumentCategory.DismissalsAndReleases.Key, "DismissalAndReleaseDocumentGeneration/Edit", "DismissalAndReleaseDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction Miscellaneous = new DocumentCategoryControllerAction(DocumentCategory.Miscellaneous.Key, "MiscellaneousDocumentGeneration/Edit", "MiscellaneousDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction PreSuitLetters = new DocumentCategoryControllerAction(DocumentCategory.PreSuitLetters.Key, "LetterDocumentGeneration/Edit", "LetterDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction SuitLetters = new DocumentCategoryControllerAction(DocumentCategory.SuitLetters.Key, "LetterDocumentGeneration/Edit", "LetterDocumentGeneration/Generate");
        public static DocumentCategoryControllerAction TaxWarrants = new DocumentCategoryControllerAction(DocumentCategory.TaxWarrants.Key, "TaxWarrantDocumentGeneration/Edit", "TaxWarrantDocumentGeneration/Generate");

        private DocumentCategoryControllerAction(string key, string displaySelection, string generateSelection)
        {
            Add(key, this);
            DisplaySelection = displaySelection;
            GenerateSelection = generateSelection;
        }

        public string DisplaySelection { get; }
        public string GenerateSelection { get; }
    }
}