using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentSelectorModel2 : IHaveAlert
    {
        public bool IsReleaseOfLisPendens { get; set; }
        public int EntityId { get; set; }
        public int ReferenceId { get; set; }
        public string EntityType { get; set; }
        public IList<string> DocumentTypes { get; set; } = new List<string>();
        public IList<string> SelectedItems { get; set; } = new List<string>();
        public string DocumentCategory { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    public class DocumentSelectorComponentModel : IAmValidatable // variation of above
    {
        public int EntityId { get; set; }
        [TsNotNull, NotNull, ValidationType(typeof(DocumentSelectionType))]
        public string EntityType { get; set; } = "";
        [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(DocumentType)), ValidationFieldLabel("Document")]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<string> DocumentTypes { get; set; } = new List<string>();
        [TsNotNull, NotNull]
        // ReSharper disable once CollectionNeverUpdated.Global
        public IList<string> SelectedItems { get; set; } = new List<string>();
        [TsNotNull, NotNull, ValidationType(typeof(DocumentCategory))]
        public string DocumentCategory { get; set; } = "";
    }
}