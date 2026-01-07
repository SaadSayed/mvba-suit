using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class EntityFileListModel : IHaveValidation, IHaveAlert
    {
        public AddNewFileModel AddNew { get; set; } = new AddNewFileModel();
        public List<EntityFileModel> Files { get; set; } = new List<EntityFileModel>();
        public int EntityId { get; set; }
        public string EntityKey { get; set; }
        public bool HideIsPublic { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}