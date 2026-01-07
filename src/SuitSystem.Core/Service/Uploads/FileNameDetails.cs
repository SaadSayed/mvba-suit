using System;

namespace SuitSystem.Core.Service.Uploads
{
	public class FileNameDetails
	{
		public FileNameDetails(DateTime createDate, string id)
		{
			CreateDate = createDate;
			Id = id;
		}

		public DateTime CreateDate { get; }
		public string Id { get; }
	}

	public class FilePathDetails
	{
		public FilePathDetails(string filePath, string newFilePath)
		{
			FilePath = filePath;
			NewFilePath = newFilePath;
		}

		public string FilePath { get; set; }
		public string NewFilePath { get; set; }
	}
}