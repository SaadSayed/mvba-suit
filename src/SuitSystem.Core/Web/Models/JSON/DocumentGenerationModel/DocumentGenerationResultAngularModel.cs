using System.Collections.Generic;
using System.Linq;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentGenerationResultAngularModel : IHaveAlert
    {
        public bool CannotGenerateMoreDocuments { get; set; }
        public bool HasEntity => DocumentTypeResults.Any(x => x.Entity != null); // *** do not replace != with is check here

        public List<DocumentTypeGenerationResultAngularModel> DocumentTypeResults { get; set; } = new List<DocumentTypeGenerationResultAngularModel>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}