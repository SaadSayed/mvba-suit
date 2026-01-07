using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class WaitForFileGenerationToComplete : RequestHandler<WaitForFileGenerationToComplete.Request, Notification>
    {
        public const string IsTheMessageProcessorRunning = "is the message processor running?";
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public WaitForFileGenerationToComplete(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool FileIsReady(string documentFilePath)
        {
            return _mediator.FileExists(documentFilePath) &&
                   GetFileLength(documentFilePath) > 0;
        }

        private static long GetFileLength(string documentFilePath)
        {
            long fileLength = 0;
            try
            {
                fileLength = new FileInfo(documentFilePath).Length;
            }
            // ReSharper disable EmptyGeneralCatchClause
            catch
            {
            }

            return fileLength;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request([NotNull] string descriptionForErrorReport, [NotNull] string outputFileName, TimeSpan timeout)
            {
                DescriptionForErrorReport = descriptionForErrorReport;
                OutputFileName = outputFileName;
                Timeout = timeout;
            }

            [NotNull]
            public string DescriptionForErrorReport { get; }
            [NotNull]
            public string OutputFileName { get; }
            public TimeSpan Timeout { get; }
        }

        private Notification WaitFor(string descriptionForErrorReport, string outputFileName, TimeSpan timeout)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            while (!FileIsReady(outputFileName) &&
                   stopwatch.Elapsed.TotalSeconds < timeout.TotalSeconds)
            {
                new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5));
            }

            if (!FileIsReady(outputFileName))
            {
                if (EnvironmentExtensions.IsProductionServer())
                    aeridyAndDevLogger.Error(ChatUser.GetAll().Where(x => x.CanFixMessageProcessor).Select(x => x.Key).ToArray().Join(" ") + " - Failed to generate " + descriptionForErrorReport + " after " + timeout.TotalSeconds + " seconds, " + IsTheMessageProcessorRunning);
                if (!EnvironmentExtensions.IsProgrammerBox())
                {
                    return Notification.ErrorFor(Constants.Messages.UnexpectedErrorDevelopersNotified + " (WaitFor)");
                }
            }

            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return WaitFor(request.DescriptionForErrorReport, request.OutputFileName, request.Timeout);
        }
    }
}