using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface]
    public class BankruptcyCourtModel
    {
        [TsNotNull, NotNull]
        public string City { get; set; } = "";
        [TsNotNull, NotNull]
        public string District { get; set; } = "";
        [TsNotNull, NotNull]
        public string Division { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel State { get; set; } = new KeyAndDescriptionReactModel("", "");
        public bool Inactive { get; set; }
    }
}