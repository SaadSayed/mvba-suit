using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyClaimsEventHistoryAngularModel
    {
        public int Id { get; set; }
        public string CreateDate { get; set; }
        public string EventDate { get; set; }
        public string EventDescription { get; set; }
        public bool CanEditEvent { get; set; }
        public string User { get; set; }
    }

    [ExportTsInterface]
    public class BankruptcyClaimsEventHistoryReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string CreateDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string EventDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string EventDescription { get; set; } = "";
        public bool CanEditEvent { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel User { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Document { get; set; } = new KeyAndDescriptionReactModel(DocumentType.None);
        [TsNotNull, NotNull]
        public string ReferenceId { get; set; } = "";
    }
}