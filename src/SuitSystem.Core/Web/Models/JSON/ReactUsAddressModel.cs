using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class ReactUsAddressModel
    {
        public ReactUsAddressModel()
        {
            CareOf = "";
            Street = "";
            City = "";
            State = new KeyAndDescriptionReactModel("", "");
            ZipCode = "";
            ZipPlus = "";
        }

        public ReactUsAddressModel([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] State state, [CanBeNull] string zipCode, [CanBeNull] string zipPlus)
            : this(careOf, street, city, new KeyAndDescriptionReactModel(state), zipCode, zipPlus)
        {
        }

        public ReactUsAddressModel([CanBeNull] string careOf, [CanBeNull] string street, [CanBeNull] string city, [CanBeNull] KeyAndDescriptionReactModel state, [CanBeNull] string zipCode, [CanBeNull] string zipPlus)
        {
            CareOf = careOf ?? "";
            Street = street ?? "";
            City = city ?? "";
            State = state ?? new KeyAndDescriptionReactModel("","");
            ZipCode = zipCode ?? "";
            ZipPlus = zipPlus ?? "";
        }

        [TsNotNull, NotNull]
        public string CareOf { get; set; }
        [TsNotNull, NotNull]
        public string City { get; set; }
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel State { get; set; }
        [TsNotNull, NotNull]
        public string Street { get; set; }
        [TsNotNull, NotNull]
        public string ZipCode { get; set; }
        [TsNotNull, NotNull]
        public string ZipPlus { get; set; }
    }
}