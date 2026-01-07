using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Models
{
    public class QueuedFileResultData
    {
        public FileDownloadInfo FileDownloadInfo { get; }
        public bool Delete { get; }

        public QueuedFileResultData(FileDownloadInfo fileDownloadInfo, bool delete = false)
        {
            FileDownloadInfo = fileDownloadInfo;
            Delete = delete;
        }
    }
}