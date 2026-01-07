using System;
using System.Diagnostics;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    [UsedImplicitly]
    public sealed class VerifyThatEndpointServerShareIsReachableAsync : RequestHandler<VerifyThatEndpointServerShareIsReachableAsync.Request, Notification<ResultType>>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IFileSystemService _fileSystemService;

        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public VerifyThatEndpointServerShareIsReachableAsync(
            IMediator mediator,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _fileSystemService = fileSystemService;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            var sharePath = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.EndpointServerSharePath);
            if (string.IsNullOrEmpty(sharePath))
            {
                return new Notification<ResultType> { Item = ResultType.Processed };
            }

            try
            {
                _ = _fileSystemService.GetFiles(sharePath, "*");
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Error trying to fetch file list from " + sharePath + " - " + exception.Message, exception);
                return new Notification<ResultType> { Item = ResultType.Error };
            }

            return new Notification<ResultType> { Item = ResultType.Processed };
        }

        [DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public MessagePriority Priority => MessagePriority.VerifyThatEndpointServerShareIsReachableAsync;
        }
    }
}