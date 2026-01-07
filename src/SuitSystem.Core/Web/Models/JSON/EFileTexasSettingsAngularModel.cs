using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class EFileTexasSettingsAngularModel : IHaveAlert
    {
        public int Id { get; set; }
        public DropDownListModel PaymentAccountInfo { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public DropDownListModel EFilingApi { get; set; }
    }

    [ExportTsInterface]
    public class EFileTexasSettingsReactModel
    {
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel PaymentAccountInfo { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel EFilingApi { get; set; } = new KeyAndDescriptionReactModel("", "");
    }
}