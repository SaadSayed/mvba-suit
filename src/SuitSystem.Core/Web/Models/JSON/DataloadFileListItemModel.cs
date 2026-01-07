using System;
using System.IO;

using MvbaMapper;

using SuitSystem.Core.Common.Dataload;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadFileListItemModel : SelectableListItem
    {
        public DataloadFileListItemModel()
        {
            // for Json deserialization
        }

        public DataloadFileListItemModel(FileAndType fileAndType)
        {
            Name = Path.GetFileName(fileAndType.FileName);
            var fileDate = File.GetLastWriteTime(fileAndType.FileName);
            FileDate = fileDate.ToString("MM/dd/yyyy");
            FileType = fileAndType.FileType.MapTo<FileTypeModel>();
            SortDate = fileDate;
        }

        public string FileDate { get; }

        public FileTypeModel FileType { get; }

        public string Name { get; }

        public DateTime SortDate { get; }
    }
}