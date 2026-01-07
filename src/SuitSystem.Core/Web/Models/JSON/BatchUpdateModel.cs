using SuitSystem.Core.Common.Persistence.Validation.Attributes;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BatchUpdateModel : IHaveAlert, IHaveValidation
    {
        public string Id { get; set; }
        [RequiresNonNullValueForPersistence]
        public string Name { get; set; }
        public bool IsDefault { get; set; }
        public string Description { get; set; }
        public string ControlNumber { get; set; }
        public BatchListModel BatchList { get; set; } = new BatchListModel();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}