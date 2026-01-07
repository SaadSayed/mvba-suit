using System.Web.Mvc;

using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Web
{
    public class QueuedFileResult : FilePathResult
    {
        [System.Diagnostics.DebuggerStepThrough]
        public QueuedFileResult(FileDownloadInfo fileDownloadInfo)
            : base(fileDownloadInfo.TempFileName, fileDownloadInfo.FileType)
        {
            FileDownloadName = fileDownloadInfo.DownloadName;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public QueuedFileResult(QueuedFileResultData fileResultData)
            : this(fileResultData.FileDownloadInfo)
        {
        }
    }
}