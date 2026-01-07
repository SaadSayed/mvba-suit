using MvbaCore;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class FilesSortByOptions : NamedConstant<FilesSortByOptions>
    {
        [DefaultKey]
        public static readonly FilesSortByOptions Name = new FilesSortByOptions("File", "Name", 1); // Case_SortUploadedFiles
        public static readonly FilesSortByOptions LastUpdatedBy = new FilesSortByOptions(nameof(FileAngularModel.LastUpdatedBy), "Last Updated By", 2);
        public static readonly FilesSortByOptions FileType = new FilesSortByOptions(nameof(FileAngularModel.FileType), "File Type", 3);
        public static readonly FilesSortByOptions CreateTime = new FilesSortByOptions("create-time", "Create Time", 3);
        public static readonly FilesSortByOptions LastUpdatedAt = new FilesSortByOptions(nameof(FileAngularModel.LastUpdatedAt), "Last Updated At", 4);

        private FilesSortByOptions(string key, string description, int displayOrderNumber)
        {
            Description = description;
            DisplayOrderNumber = displayOrderNumber;
            Add(key, this);
        }

        public string Description { get; }
        public int DisplayOrderNumber { get; }
    }
}