using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxRecordRequestModel : IHaveValidation
    {
        [TrimmedValueMaxLength(4)]
        [RequiresNonNullValueForPersistence]
        public int? TaxYear { get; set; }
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public int TaxRecordId { get; set; }
        public string Key { get; set; }
        public int PropertyAccountId { get; set; }
        public decimal? BaseTax { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}