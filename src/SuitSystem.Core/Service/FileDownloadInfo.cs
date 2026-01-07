using System;

using MvbaCore;

namespace SuitSystem.Core.Service
{

    [Serializable]
    public class FileDownloadInfo
    {
        public FileDownloadInfo(string tempFileName, string fileType, string downloadName)
        {
            TempFileName = tempFileName;
            FileType = fileType;
            DownloadName = downloadName;
        }

        public string TempFileName { get; }
        public string FileType { get; }
        public string DownloadName { get; }
        public Notification Notification { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;
            if (ReferenceEquals(this, obj))
                return true;
            if (obj.GetType() != GetType())
                return false;
            return Equals((FileDownloadInfo)obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(TempFileName, FileType, DownloadName);
        }

        protected bool Equals(FileDownloadInfo other)
        {
            return string.Equals(TempFileName, other.TempFileName) && string.Equals(FileType, other.FileType) && string.Equals(DownloadName, other.DownloadName);
        }
    }
}