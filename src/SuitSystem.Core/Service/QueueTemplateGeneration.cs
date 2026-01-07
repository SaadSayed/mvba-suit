using System;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class QueueTemplateGeneration : RequestHandler<QueueTemplateGeneration.Request, Notification>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _messageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public QueueTemplateGeneration(
            IRavenDbMessageRepository messageRepository,
            IMediator mediator)
        {
            _messageRepository = messageRepository;
            _mediator = mediator;
        }

        private Notification Queue(
            IXpertdocTemplateData templateData,
            string templateClassName,
            string documentDescriptionForErrorReport,
            string documentFilePath,
            User user,
            bool userIsWaiting)
        {
            templateData.TemplateDllPath = templateClassName + ".dll";
            templateData.TemplateClassName = templateClassName;
            templateData.OutputPath = documentFilePath;

            try
            {
                _messageRepository.Save(templateData, MessageSource.Suit, MessageTaskType.GenerateXpertdocDocument, user.LoginName, userIsWaiting ? MessagePriority.GenerateDocumentThatGoesBackToUserForDownload : MessagePriority.GenerateDocumentInBackground);
            }
            catch (Exception exception)
            {
                var message = "Unable to generate " + documentDescriptionForErrorReport + " due to error creating document generation request file -- " + exception.Message;
                aeridyAndDevLogger.Error(message, exception);
                return Notification.ErrorFor(message);
            }

#if DEBUG
            if ("ignore-user-is-waiting-for-real-data-test".TryGetBoolFromSessionStorage(false))
            {
                userIsWaiting = false; // this keeps the test from waiting for 300 seconds for the file to generate
            }
#endif

            if (userIsWaiting)
            {
                var result = _mediator.Send(new WaitForFileGenerationToComplete.Request(documentDescriptionForErrorReport, documentFilePath, new TimeSpan(0, 5, 0))).Result;
                if (EnvironmentExtensions.IsBuildServer())
                {
                    return Notification.Empty; // otherwise could cause throw down the line
                }

                return result;
            }

            return Notification.Empty;
        }

        protected override Notification Handle(Request request)
        {
            return Queue(
                request.TemplateData,
                request.TemplateClassName,
                request.DocumentDescriptionForErrorReport,
                request.DocumentFilePath,
                request.User,
                request.UserIsWaiting);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(
                IXpertdocTemplateData templateData,
                string templateClassName,
                string documentDescriptionForErrorReport,
                string documentFilePath,
                User user,
                bool userIsWaiting = false)
            {
                TemplateData = templateData;
                TemplateClassName = templateClassName;
                DocumentDescriptionForErrorReport = documentDescriptionForErrorReport;
                DocumentFilePath = documentFilePath;
                User = user;
                UserIsWaiting = userIsWaiting;
            }

            public IXpertdocTemplateData TemplateData { get; }
            public string TemplateClassName { get; }
            public string DocumentDescriptionForErrorReport { get; }
            public string DocumentFilePath { get; }
            public User User { get; }
            public bool UserIsWaiting { get; }
        }
    }
}