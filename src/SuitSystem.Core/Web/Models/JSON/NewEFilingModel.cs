using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class NewEFilingModel : IHaveAlert, IHaveValidation
    {
        [RequiresNonNullValueForPersistence]
        public DropDownListModel LegalDocument { get; set; } = new DropDownListModel();
        [RequiresNonNullValueForPersistence]
        public DropDownListModel FilingAttorney { get; set; } = new DropDownListModel();
        public IList<SimpleEFileTexasCodeModel> OptionalServices { get; set; } = new List<SimpleEFileTexasCodeModel>();
        public string Description { get; set; }
        public string Comments { get; set; }
        public bool CommentsNotAllowed { get; set; }
        public bool CommentsRequired { get; set; }
        public string CaseId { get; set; }
        public string CourtCode { get; set; }
        public int EnvelopeId { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}