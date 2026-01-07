using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class JurisdictionDataloadMapperCodeEditItemModel : IHaveValidation, IHaveAlert
    {
        public string Comment { get; set; }

        public string OurCode { get; set; }

        public KeyValue OurCodeOption { get; set; } = new KeyValue();

        [RequiresNonNullValueForPersistence]
        public DropDownListItemModel StringMatchType { get; set; }

        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(10)]
        public string TheirCode { get; set; }

        public string OriginalTheirCode { get; set; }

        public string Id { get; set; }
        public string LastUsed { get; set; }
        public bool Ignore { get; set; }
        public KeyValue OurOtherCodeOption { get; set; }
        public string OurOtherCode { get; set; }

        public string JurisdictionDataloadKey { get; set; }
        public string MappingCodeType { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public string ClassName { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
    }

    public class JurisdictionDataloadMapperCodeComponentModel : IAmValidatable // subset of the above
    {
        [TsNull, CanBeNull]
        public string OurCode { get; set; }
        public bool Ignore { get; set; }
        [TsNull, CanBeNull]
        public string TheirCode { get; set; }
        [TsNotNull, NotNull, ValidationType(typeof(StringMatchType))]
        public SelectedValueWithKey StringMatchType { get; set; } = new SelectedValueWithKey();
        [TsNull, CanBeNull]
        public string OurOtherCode { get; set; }
        [TsNull, CanBeNull]
        public string Comment { get; set; }
    }
}