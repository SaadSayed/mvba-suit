using JetBrains.Annotations;

namespace SuitSystem.Core.Common.Dataload
{
	public class FileAndType
	{
		[NotNull]
        public string FileName { get; set; } = "";
        [NotNull]
        public FileType FileType { get; set; } = FileType.Unknown;
    }
}