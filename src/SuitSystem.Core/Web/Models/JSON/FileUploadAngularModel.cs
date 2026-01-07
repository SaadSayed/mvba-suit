using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class FileUploadAngularModel : IHaveAlert
    {
        public int Id { get; set; }
        public string EntityType { get; set; }
        public string Details { get; set; }
        public IList<FileAngularModel> Files { get; set; } = new List<FileAngularModel>();
        public DropDownListModel FileType { get; set; } = new DropDownListModel();
        public AddNewFileModel AddNew { get; set; } = new AddNewFileModel();
        public bool PermissionToDeleteUploadedFiles { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}