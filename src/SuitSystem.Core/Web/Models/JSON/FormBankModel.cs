namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class FormAngularModel : IHaveValidation, IHaveAlert
    {
        public DropDownListModel Attorney { get; set; } = new DropDownListModel();
        public string LastUpdated { get; set; }
        public bool HasBeenUpdated { get; set; }
        public string CreateDetails { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Id { get; set; }
        public bool Inactive { get; set; }
        public AddNewFormFileModel AddNew { get; set; } = new AddNewFormFileModel();
        public bool HasFile { get; set; }
        public string FileName { get; set; }
        public string EntityType { get; set; }
        public string Url { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }

    public class AddNewFormFileModel : IHaveAlert
    {
        public string Id { get; set; }
        public string FileName { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}