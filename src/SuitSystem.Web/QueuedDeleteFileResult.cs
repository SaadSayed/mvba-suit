using System;
using System.IO;
using System.Threading;
using System.Web;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Web
{
    public class QueuedDeleteFileResult : QueuedFileResult
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly string _userLogin;

        [System.Diagnostics.DebuggerStepThrough]
        public QueuedDeleteFileResult(
            FileDownloadInfo fileDownloadInfo,
            IRavenDbMessageRepository ravenDbMessageRepository,
            IMediator mediator)
            : base(fileDownloadInfo)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
            _userLogin = mediator.CurrentUser().LoginName;
        }
        [System.Diagnostics.DebuggerStepThrough]
        public QueuedDeleteFileResult(
            QueuedDeleteFileResultData data)
            : base(data.FileDownloadInfo)
        {
            _mediator = data.Mediator;
            _ravenDbMessageRepository = data.RavenDbMessageRepository;
            _userLogin = data.Mediator.CurrentUser().LoginName;
        }

        protected override void WriteFile(HttpResponseBase response)
        {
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
            DeleteFileAsync.QueueDeletionAndDeletePreviouslyQueued(FileName, _userLogin, runAfter, _ravenDbMessageRepository, _mediator);
        }
    }
}