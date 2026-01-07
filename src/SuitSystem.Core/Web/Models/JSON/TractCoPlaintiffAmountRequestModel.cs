using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TractCoPlaintiffAmountRequestModel : IHaveValidation
    {
        [TrimmedValueMaxLength(4)]
        [RequiresNonNullValueForPersistence]
        public int? Year { get; set; }
        public int Id { get; set; }
        public int TractCoPlaintiffId { get; set; }
        public decimal? BaseAmount { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}