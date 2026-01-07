using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class ReactGlobalAddressModel
    {
        [TsNotNull, NotNull]
        public string CareOf { get; set; } = "";
        [TsNotNull, NotNull]
        public string City { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Country { get; set; } = new KeyAndDescriptionReactModel(Common.Constants.Country.UnitedStates);
        [TsNotNull, NotNull]
        public string CountryName { get; set; } = "";
        [TsNotNull, NotNull]
        public string PostalCode { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel State { get; set; } = new KeyAndDescriptionReactModel();
        [TsNotNull, NotNull]
        public string Street { get; set; } = "";
        [TsNotNull, NotNull]
        public string ZipCode { get; set; } = "";
        [TsNotNull, NotNull]
        public string ZipPlus { get; set; } = "";
    }
}