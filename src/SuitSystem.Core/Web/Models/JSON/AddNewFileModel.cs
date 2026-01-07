using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class AddNewFileModel : IHaveAlert, IHaveValidation
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string EntityType { get; set; }
        [RequiresNonNullValueForPersistence]
        public SelectedValueWithId FileType { get; set; } = new SelectedValueWithId();
        public string FileDescription { get; set; }
        public string FileName { get; set; }
        public bool Stamped { get; set; }
        public bool IsPublic { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}