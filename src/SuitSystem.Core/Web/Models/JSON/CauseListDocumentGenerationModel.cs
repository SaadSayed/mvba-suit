using System.Collections.Generic;

using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CauseListDocumentGenerationModel : IHaveValidation, IHaveAlert
    {
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public List<CaseSetListModel> OrderedCases { get; set; } = new List<CaseSetListModel>();
        public bool IncludeAccountNumbers { get; set; } = true;
        public bool HasOptionToIncludeAccountNumbers { get; set; }
        public bool HasOrderedCases { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}