using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CertifiedMailGenerationModel : IHaveValidation, IHaveAlert
    {
        public bool GenerateCertificateOfService { get; set; }
        public string Reference { get; set; }
        public List<LetterDefendantModel> Defendants { get; set; } = new List<LetterDefendantModel>();
        public List<LetterAttorneyModel> Attorneys { get; set; } = new List<LetterAttorneyModel>();
        public bool HasSelectedDefendantsMaintainOrder { get; set; }
        public bool HasSelectedAttorneys { get; set; }
        public bool HasOptionToGenerateCertificateOfService { get; set; }
        public bool HasReference { get; set; }
        public string SecondaryAttorney { get; set; }
        public bool HasSecondaryAttorneyName { get; set; }
        public DocumentGenerationAngularModel DocumentGeneration { get; set; } = new DocumentGenerationAngularModel();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}