using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Web;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Web
{
    public class QueuedDeleteMultipleFileResult : QueuedFileResult
    {
        private readonly IReadOnlyList<FileDownloadInfo> _fileDownloadInfos;
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly string _userLogin;

        [System.Diagnostics.DebuggerStepThrough]
        public QueuedDeleteMultipleFileResult(
            QueuedDeleteMultipleFileResultData data) : this(data.FileDownloadInfo, data.RavenDbMessageRepository, data.Mediator)
        {

        }
        [System.Diagnostics.DebuggerStepThrough]
        private QueuedDeleteMultipleFileResult(
            IReadOnlyList<FileDownloadInfo> fileDownloadInfos,
            IRavenDbMessageRepository ravenDbMessageRepository,
            IMediator mediator)
            : base(CreateZip(fileDownloadInfos, mediator))
        {
            _fileDownloadInfos = fileDownloadInfos;
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _mediator = mediator;
            _userLogin = mediator.CurrentUser().LoginName;

            var runAfter = mediator.CurrentDateTime().Date.AddDays(1).AddMinutes(-30); // set it to be deletable at 11:30pm
            foreach (var downloadInfo in fileDownloadInfos)
            {
                DeleteFileAsync.QueueDeletionAndDeletePreviouslyQueued(
                    downloadInfo.TempFileName,
                    _userLogin,
                    runAfter,
                    _ravenDbMessageRepository,
                    _mediator);
            }
        }

        private static FileDownloadInfo CreateZip(IReadOnlyList<FileDownloadInfo> fileDownloadInfos, IMediator mediator)
        {
            var fileName = Path.Combine(mediator.Send(new GetTempPath.Request()).Result,
                "MultipleDocuments_" + mediator.CurrentUser().LoginName + "_" + mediator.CurrentDateTime().DisplayAs_19760923_UNDERSCORE_211532() + ".zip");

            try
            {
                BuildZipFile(fileDownloadInfos, fileName);
            }
            catch (IOException)
            {
                // can fail if the system thinks the file is still in use, so wait and try once more
                new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(30));
                BuildZipFile(fileDownloadInfos, fileName);
            }

            return new FileDownloadInfo(fileName, "application/zip", Path.GetFileName(fileName));
        }

        private static void BuildZipFile(IReadOnlyList<FileDownloadInfo> fileDownloadInfos, string fileName)
        {
            using (var memoryStream = new MemoryStream())
            {
                var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true);
                foreach (var downloadInfo in fileDownloadInfos)
                {
                    var file1 = archive.CreateEntry(downloadInfo.DownloadName);
                    using (var stream = file1.Open())
                    {
                        using (var f = File.OpenRead(downloadInfo.TempFileName))
                        {
                            var bytes = f.ReadAllBytes();
                            stream.Write(bytes, 0, bytes.Length);
                        }
                    }
                }

                var bytesToWrite = memoryStream.ToArray();
                File.WriteAllBytes(fileName, bytesToWrite);
            }
        }

        protected override void WriteFile(HttpResponseBase response)
        {
            // tell the stream to send the zip file
            try
            {
                base.WriteFile(response);
            }
            catch (IOException ioException)
            {
                if (ioException.Message.Contains("being used"))
                {
                    new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(30));
                    base.WriteFile(response);
                }
                else
                {
                    throw;
                }
            }
            finally
            {
                QueueFileDeletion();
            }
        }

        private void QueueFileDeletion()
        {
            var runAfter = _mediator.CurrentDateTime().Date.AddDays(1).AddMinutes(-30); // set it to be deletable at 11:30pm
            DeleteFileAsync.QueueDeletionAndDeletePreviouslyQueued(
                FileName,
                _userLogin,
                runAfter,
                _ravenDbMessageRepository,
                _mediator);

            foreach (var downloadInfo in _fileDownloadInfos)
            {
                DeleteFileAsync.QueueDeletionAndDeletePreviouslyQueued(
                    downloadInfo.TempFileName,
                    _userLogin,
                    runAfter,
                    _ravenDbMessageRepository,
                    _mediator);
            }
        }
    }
}