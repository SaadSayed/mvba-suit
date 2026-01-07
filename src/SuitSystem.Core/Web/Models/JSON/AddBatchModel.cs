using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface, TsIgnoreBase]
    public class AddBatchModel : IHaveValidation
    {
        [RequiresNonNullValueForPersistence]
        [TrimmedValueMaxLength(30)]
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; } = true;
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public class ImportAccountsBatchModel : IHaveAlert
    {
        public string BatchName { get; set; }
        public IEnumerable<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}