using JetBrains.Annotations;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SaleFilterModel
    {
        public DropDownListModel County { get; set; } = new DropDownListModel();
        public DropDownListModel Year { get; set; } = new DropDownListModel();
        public DropDownListModel Month { get; set; } = new DropDownListModel();
    }

    public class SaleFilterComponentModel : IAmValidatable
    {
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithId County { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithId Year { get; set; }
        [TsNull, CanBeNull]
        public DropDownListRequestModelHavingSelectedValueWithKey Month { get; set; }
    }
}