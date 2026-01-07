using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SubjurisdictionCollectionFeeModel : IHaveAlert, IHaveValidation
    {
        public decimal CollectionFeeRate { get; set; }
        public int Id { get; set; }
        public int EffectiveYear { get; set; }
        public int SubjurisdictionId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }

    [UsedImplicitly]
    public class SubjurisdictionCollectionFeeComponentModel : IAmValidatable // variant of above
    {
        [TsNotNull, NotNull, ValidationType(FieldValidationType.NonNegativeRate)]
        public string CollectionFeeRate { get; set; } = "";
        [TsNotNull, NotNull, ValidationType(typeof(SubjurisdictionCollectionFee))]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
        public string EffectiveYear { get; set; } = "";
    }
}
