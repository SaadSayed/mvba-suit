using System.Collections.Generic;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [ExportTsInterface, TsIgnoreBase]
    public class ShareWorkingSetsWithUserModel : IHaveAlert, IHaveValidation
    {
        // ReSharper disable once CollectionNeverUpdated.Global
        public List<int> WorkingSetIds { get; set; } = new List<int>();
        [RequiresNonNullValueForPersistence]
        public DropDownListModel User { get; set; }
        public string Comment { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}