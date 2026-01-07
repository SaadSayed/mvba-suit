using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;
using MvbaCore.Logging;
using MvbaCore.Services;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Messaging;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

using PathUtility = SuitSystem.Core.Utilities.PathUtility;

namespace SuitSystem.Core.Web.Actions
{
    public class ProcessMessageResult : IHaveAlert
    {
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [UsedImplicitly]
    public sealed class ProcessMessage : RequestHandler<ProcessMessage.Request, ProcessMessageResult>
    {
        private const int MaxAttempts = 10;
        private static readonly string TooManyAttemptsErrorMessage = "Too Many Attempts (" + MaxAttempts + ")";
        private static readonly ILog developerCriticalErrorsLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly ICachingRepository _cachingRepository;
        private readonly IFileSystemService _fileSystemService;

        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _messageRepository;
        private readonly Random _random;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [DebuggerStepThrough]
        public ProcessMessage(
            IMediator mediator,
            IFileSystemService fileSystemService,
            IRavenDbSaveService ravenDbSaveService,
            ICachingRepository cachingRepository,
            IRavenDbMessageRepository messageRepository,
            IRavenDbRepository ravenDbRepository,
            IUnitOfWork unitOfWork)
        {
            _mediator = mediator;
            _fileSystemService = fileSystemService;
            _ravenDbSaveService = ravenDbSaveService;
            _cachingRepository = cachingRepository;
            _messageRepository = messageRepository;
            _ravenDbRepository = ravenDbRepository;
            _unitOfWork = unitOfWork;
            _random = new Random();
        }

        private ProcessMessageResult Process(MessageRequest messageRequest)
        {
            var messageDir = PathUtility.SuitMessages;
            var errorDirectory = Path.Combine(messageDir, "Errors");
            var archiveDirectory = Path.Combine(messageDir, "Archive");
            try
            {
                Logger.Log(NotificationSeverity.Warning, "Processing " + messageRequest.GetBareMessageId());
                if (!_mediator.FileExists(messageRequest.Data))
                {
                    HandleError(messageRequest, "Data file is missing.", errorDirectory);
                    return new ProcessMessageResult { Alert = Alert.Failure("Data file is missing.") };
                }

                if (messageRequest.Attempts >= MaxAttempts)
                {
                    HandleError(messageRequest, TooManyAttemptsErrorMessage, errorDirectory);
                    return new ProcessMessageResult { Alert = Alert.Failure(TooManyAttemptsErrorMessage) };
                }

                try
                {
                    if (messageRequest.TaskType == (int)MessageTaskType.MediatR)
                    {
                        var messageObject = DeserializeMessageDataObject(messageRequest);

                        var result = _mediator.Send(messageObject).Result;

                        if (result.Item == ResultType.DelayProcessing)
                        {
                            _unitOfWork.Rollback();
                            var seconds = _random.Next(5, 10);
                            messageRequest.RunAfter = _mediator.CurrentDateTime().AddSeconds(seconds).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                            messageRequest.Attempts++;

                            Logger.Log(NotificationSeverity.Info, "Delay the processing by " + seconds + " seconds ...");
                            _ravenDbSaveService.Save(messageRequest);
                            return new ProcessMessageResult { Alert = Alert.Warning("Delay the processing by " + seconds + " seconds ...") };
                        }

                        if (result.Item == ResultType.ProcessAgain)
                        {
                            _unitOfWork.Rollback();
                            Logger.Log(NotificationSeverity.Info, "Process again ...");
                            var seconds = _random.Next(60, 120);
                            messageRequest.RunAfter = _mediator.CurrentDateTime().AddSeconds(seconds).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                            messageRequest.Attempts++;
                            _ravenDbSaveService.Save(messageRequest);
                            _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(errorDirectory), result.ToString());
                            // unable to handle message at this time, try again in a couple of minutes
                            return new ProcessMessageResult { Alert = Alert.Warning("Process again ...") };
                        }

                        if (!result.HasErrors && result.Item != ResultType.Error)
                        {
                            _unitOfWork.Commit(false);
                            HandleSuccess(messageRequest, archiveDirectory);
                            return new ProcessMessageResult { Alert = Alert.Success(messageRequest.Id) };
                        }
                        else // ResultType.Error
                        {
                            _unitOfWork.Rollback();
                            HandleError(messageRequest, "=> Failed to process " + messageRequest.GetBareMessageId(), errorDirectory, result);
                        }
                    }
                    else
                    {
                        var messageHandlers = IoCUtility.GetAllInstances<IMessageHandler>();
                        var handlers = messageHandlers.Where(x => x.CanHandle(messageRequest)).ToList();
                        if (!handlers.Any())
                        {
                            HandleError(messageRequest, "=> Don't have a handler for " + messageRequest.GetBareMessageId(), errorDirectory);
                            return new ProcessMessageResult { Alert = Alert.Failure("Don't have a handler for " + messageRequest.GetBareMessageId()) };
                        }

                        if (handlers.Count > 1)
                        {
                            HandleError(messageRequest, "=> Found multiple handlers for " + messageRequest.GetBareMessageId(), errorDirectory);
                            return new ProcessMessageResult { Alert = Alert.Failure("Found multiple handlers for " + messageRequest.GetBareMessageId()) };
                        }

                        var result = handlers.Single().Handle(messageRequest, messageRequest.Data);

                        if (!result.Item2.HasErrors)
                        {
                            var deleteFile = result.Item1;
                            if (deleteFile is null)
                            {
                                _unitOfWork.Rollback();
                                var seconds = _random.Next(5, 60);
                                messageRequest.RunAfter = _mediator.CurrentDateTime().AddSeconds(seconds).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                                _ravenDbSaveService.Save(messageRequest);
                                // unable to handle message at this time, try again later
                                return new ProcessMessageResult { Alert = Alert.Warning("Delay the processing by " + seconds + " seconds ...") };
                            }

                            if (deleteFile.Value)
                            {
                                _unitOfWork.Commit(false);
                                HandleSuccess(messageRequest, archiveDirectory);
                                return new ProcessMessageResult { Alert = Alert.Success(messageRequest.Id) };
                            }
                            else
                            {
                                _unitOfWork.Rollback();
                                HandleError(messageRequest, "=> Failed to process " + messageRequest.GetBareMessageId(), errorDirectory, result.Item2);
                            }
                        }
                        else
                        {
                            _unitOfWork.Rollback();
                            HandleError(messageRequest, "=> Failed to process " + messageRequest.GetBareMessageId(), errorDirectory, result.Item2);
                        }
                    }
                }
                finally
                {
                    _cachingRepository.EvictAll();
                }
            }
            catch (NHibernate.LazyInitializationException e)
            {
                var reasonFilePath = messageRequest.GetErrorReasonHeaderFileName(errorDirectory);
                if (e.Message.Contains("no session or session was closed") && !_mediator.FileExists(reasonFilePath))
                {
                    var seconds = _random.Next(5, 60 * 5);
                    messageRequest.RunAfter = _mediator.CurrentDateTime().AddSeconds(seconds).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                    var requestFilePath = messageRequest.GetHeaderFileName(messageDir);
                    JsonReaderWriter.SerializeToFile(messageRequest, requestFilePath);
                    _mediator.WriteFile(reasonFilePath, e.ToString());
                }
                else
                {
                    HandleError(messageRequest, "=> Error while processing " + messageRequest.GetBareMessageId(), errorDirectory, e);
                }
            }
            catch (IOException e)
            {
                if (e.Message.StartsWith("Could not find file") || e.Message.Contains("SMB1"))
                {
                    HandleError(messageRequest, "=> Error while processing " + messageRequest.GetBareMessageId(), errorDirectory, e);
                }
                else
                {
                    Console.WriteLine("================================================================ file contention for " + messageRequest.GetBareMessageId() + " = " + e.Message);
                    var seconds = _random.Next(60, 120);
                    messageRequest.RunAfter = _mediator.CurrentDateTime().AddSeconds(seconds).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                    messageRequest.Attempts++;
                    _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(errorDirectory), e.ToString());
                    _ravenDbSaveService.Save(messageRequest);
                }
            }
            catch (InvalidOperationException e)
            {
                var reasonFilePath = messageRequest.GetErrorReasonHeaderFileName(errorDirectory);
                if (e.Message.Contains("Version store out of memory") && !_mediator.FileExists(reasonFilePath))
                {
                    developerCriticalErrorsLogger.Error("Hit Version store out of memory on message " + messageRequest.GetBareMessageId() + " re-queueing it with processing delay.");
                    var seconds = _random.Next(5, 60 * 5);
                    messageRequest.RunAfter = _mediator.CurrentDateTime().AddSeconds(seconds).ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                    var requestFilePath = messageRequest.GetHeaderFileName(messageDir);
                    JsonReaderWriter.SerializeToFile(messageRequest, requestFilePath);
                    _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(errorDirectory), e.ToString());
                }
                else
                {
                    HandleError(messageRequest, "=> Error while processing " + messageRequest.GetBareMessageId(), errorDirectory, e);
                }
            }
            catch (Exception e)
            {
                if (e.GetType().Name.Contains("LazyInitializationException"))
                {
                    if (!e.Message.EndsWith("Could not initialize proxy - no Session."))
                    {
                        HandleError(messageRequest, "=> Error while processing " + messageRequest.GetBareMessageId(), errorDirectory, e);
                    }
                }
                else
                {
                    HandleError(messageRequest, "=> Error while processing " + messageRequest.GetBareMessageId(), errorDirectory, e);
                }
            }

            return new ProcessMessageResult { Alert = Alert.Failure("Error while processing " + messageRequest.GetBareMessageId()) };
        }

        private void HandleError(MessageRequest messageRequest, string reason, string errorDirectory, Exception exception = null)
        {
            MoveHeaderFileToErrors(messageRequest, errorDirectory);
            developerCriticalErrorsLogger.Error(reason + ": " + messageRequest.Id);
            if (reason == TooManyAttemptsErrorMessage)
            {
                return;
            }

            if (exception is null)
            {
                _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(errorDirectory), reason);
            }
            else
            {
                _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(errorDirectory), reason + Environment.NewLine + exception);

                developerCriticalErrorsLogger.Error(reason, exception);
                if (EnvironmentExtensions.IsProductionServer())
                {
                    var fogbugzNotifier = IoCUtility.GetInstance<IFogbugzNotifier>();
                    fogbugzNotifier.Notify(reason, exception.ToString());
                }
            }
        }

        private void HandleError(MessageRequest messageRequest, string reason, string errorDirectory, NotificationBase notification)
        {
            MoveHeaderFileToErrors(messageRequest, errorDirectory);
            if (notification is null || !notification.HasErrors)
            {
                developerCriticalErrorsLogger.Error(reason);
                _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(errorDirectory), reason);
            }
            else
            {
                _mediator.WriteFile(messageRequest.GetErrorReasonHeaderFileName(errorDirectory), reason + Environment.NewLine + notification);
            }
        }

        private void HandleSuccess(MessageRequest messageRequest, string archiveDirectory)
        {
            MoveHeaderFileToArchive(messageRequest, archiveDirectory);
            MoveDataFileToArchive(messageRequest, archiveDirectory);
        }

        private void MoveDataFileToArchive(MessageRequest messageRequest, string archiveDirectory)
        {
            var newFile = messageRequest.GetDataFileName(archiveDirectory);
            _mediator.Send(new MoveFileTryForever.Request(messageRequest.Data, newFile, true, () => true)).Wait();
        }

        private void MoveHeaderFileToArchive(MessageRequest messageRequest, string archiveDirectory)
        {
            var newFile = messageRequest.GetHeaderFileName(archiveDirectory);
            _messageRepository.Delete(messageRequest);

            if (_mediator.FileExists(newFile))
            {
                _mediator.DeleteFile(newFile);
            }

            JsonReaderWriter.SerializeToFile(messageRequest, newFile);
        }

        private void MoveHeaderFileToErrors(MessageRequest messageRequest, string errorDirectory)
        {
            messageRequest.Attempts = 0;
            messageRequest.RunAfter = null;
            var requestFilePath = messageRequest.GetHeaderFileName(errorDirectory);
            JsonReaderWriter.SerializeToFile(messageRequest, requestFilePath);
            _messageRepository.Delete(messageRequest);
        }

        private IRequest<Notification<ResultType>> DeserializeMessageDataObject(MessageRequest messageRequest)
        {
            var messageObjectType = Type.GetType(messageRequest.TypeOfData);
            IRequest<Notification<ResultType>> messageObject;
            using (var stream = _fileSystemService.OpenRead(messageRequest.Data))
            {
                messageObject = (IRequest<Notification<ResultType>>)new JsonReaderWriter { UseTypePropertyToMapConcreteObjects = true, UsePrivateSetters = true }.DeserializeFromStream(stream, messageObjectType);
            }

            return messageObject;
        }

        protected override ProcessMessageResult Handle(Request request)
        {
            var message = _ravenDbRepository.Get<MessageRequest>(request.MessageId);
            if (message is null)
            {
                return new ProcessMessageResult
                {
                    Alert = Alert.Empty()
                };
            }
            return Process(message);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<ProcessMessageResult>
        {
            public Request(string messageId)
            {
                MessageId = messageId;
            }

            [TsNotNull, NotNull]
            public string MessageId { get; }
        }
    }
}