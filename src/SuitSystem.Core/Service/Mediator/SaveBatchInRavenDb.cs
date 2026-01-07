using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class SaveBatchInRavenDb : RequestHandler<SaveBatchInRavenDb.Request, Alert>
    {
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);

        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public SaveBatchInRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert SaveBatchInRaven(RavenBatch batch)
        {
            try
            {
                _ravenDbSaveService.Save(batch);
                return Alert.Empty();
            }
            catch (Exception exception)
            {
                developerLogger.Log(NotificationSeverity.Error, exception);
                return Alert.Failure(exception.Message, 500);
            }
        }

        protected override Alert Handle(Request request)
        {
            return SaveBatchInRaven(request.Batch);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] RavenBatch batch)
            {
                Batch = batch;
            }

            public RavenBatch Batch { get; }
        }
    }
}