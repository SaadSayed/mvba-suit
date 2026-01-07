using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    public class DocumentGenerationAngularModel
    {
        public string DocumentTypesDisplay { get; set; }
        public IList<string> DocumentTypes { get; set; } = new List<string>();
        public string Details { get; set; }
        public string DocumentCategory { get; set; }
        public string EntityId { get; set; }
        public string EntityType { get; set; }
        public Alert Alert { get; set; } = Alert.Empty();
    }

    /// <summary>
    /// subset of DocumentGenerationModel2
    /// </summary>
    [ExportTsInterface, TsIgnoreBase]
    public class DocumentGenerationRequestComponentModel : IAmValidatable
    {
        [TsNotNull, NotNull, ValidationType(typeof(DocumentType))]
        public IList<string> DocumentTypes { get; set; } = new List<string>();
        [TsNotNull, NotNull, ValidationType(typeof(DocumentCategory))]
        public string DocumentCategory { get; set; } = "";
        [TsNotNull, NotNull]
        public string EntityId { get; set; } = "";
        [TsNull, CanBeNull, ValidationType(typeof(DocumentSelectionType))]
        public string EntityType { get; set; }
        [TsNull, CanBeNull]
        public string Details { get; set; }
    }
}