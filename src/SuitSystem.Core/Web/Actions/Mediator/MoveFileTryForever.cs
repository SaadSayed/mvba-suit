using System;
using System.IO;
using System.Threading;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Logging;
using MvbaCore.Services;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class MoveFileTryForever : RequestHandler<MoveFileTryForever.Request>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MoveFileTryForever(
            IFileSystemService fileSystemService,
            IMediator mediator)
        {
            _fileSystemService = fileSystemService;
            _mediator = mediator;
        }

        public void TryMoveFileUntilSuccessful(string source, string dest, bool removeIfDestinationExists, Func<bool> checkIfRunning)
        {
            while (checkIfRunning())
            {
                if (!_fileSystemService.FileExists(source))
                {
                    Logger.Log(NotificationSeverity.Warning, "=> Unable to move file " + source + " to " + dest + " -- does not exist");
                    return;
                }

                try
                {
                    if (removeIfDestinationExists)
                    {
                        if (_fileSystemService.FileExists(dest))
                        {
                            _fileSystemService.DeleteFile(dest);
                        }
                    }

                    _fileSystemService.MoveFile(source, dest);
                    return;
                }
                catch (ApplicationException aException)
                {
                    if (!_fileSystemService.FileExists(source))
                    {
                        Logger.Log(NotificationSeverity.Warning, "=> Unable to move file " + source + " to " + dest + " -- does not exist");
                        return;
                    }

                    if (aException.InnerException is IOException exception)
                    {
                        var ioException = exception;
                        if (ioException.Message.StartsWith("Cannot create a file when that file already exists"))
                        {
                            try
                            {
                                _mediator.DeleteFile(source);
                                return;
                            }
                            catch (Exception ex)
                            {
                                Logger.Log(NotificationSeverity.Error, "=> Unable to delete file that also exists in destination folder " + source, ex);
                            }
                        }
                        else if (ioException.Message.StartsWith("The process cannot access the file because it is being used by another process."))
                        {
                            if (checkIfRunning())
                            {
                                // tries forever
                                new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(10));
                                continue;
                            }

                            return;
                        }
                    }

                    throw;
                }
            }
        }

        protected override void Handle(Request request)
        {
            try
            {
                // ReSharper disable once AssignNullToNotNullAttribute
                TryMoveFileUntilSuccessful(request.FullSourcePath, request.FullDestinationPath, request.RemoveIfDestinationExists, request.Running);
            }
            catch (Exception moveFileException)
            {
                Logger.Log(NotificationSeverity.Error, "=> Unable to move file " + request.FullSourcePath + " to " + request.FullSourcePath, moveFileException);
            }
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(string fullSourcePath, string fullDestinationPath, bool removeIfDestinationExists = false, Func<bool> checkIfRunning = null)
            {
                Running = checkIfRunning ?? (() => true);
                FullSourcePath = fullSourcePath;
                FullDestinationPath = fullDestinationPath;
                RemoveIfDestinationExists = removeIfDestinationExists;
            }

            public string FullSourcePath { get; }
            public string FullDestinationPath { get; }
            public bool RemoveIfDestinationExists { get; }
            public Func<bool> Running { get; }
        }
    }
}