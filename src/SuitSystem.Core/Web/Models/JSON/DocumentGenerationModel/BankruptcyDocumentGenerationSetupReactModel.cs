using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{
    [ExportTsInterface]
    public class BankruptcyDocumentGenerationSetupReactModel
    {
        [TsNotNull, NotNull]
        public IList<DocumentTypeReactModel> DocumentTypes { get; set; } = new List<DocumentTypeReactModel>();
        [TsNotNull, NotNull]
        public IList<KeyAndDescriptionReactModel> DocumentCategories { get; set; } = new List<KeyAndDescriptionReactModel>();
    }
}