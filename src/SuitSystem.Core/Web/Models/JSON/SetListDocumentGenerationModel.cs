using System.Collections.Generic;

using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SetListDocumentGenerationModel : IHaveValidation, IHaveAlert
    {
        public bool HasSetList { get; set; }
        public string County { get; set; }
        public string Court { get; set; }
        public string SettingDate { get; set; }
        public string SettingTime { get; set; }
        public IList<SettingCase2> OrderedCases { get; set; } = new List<SettingCase2>();
        public bool HasOrderedCases { get; set; }
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public bool HasOptionToIncludeAccountNumbers { get; set; }
        public bool IncludeAccountNumbers { get; set; } = true;
        public Alert Alert { get; set; } = Alert.Success("");

        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}