using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.LastActions;
using SuitSystem.Core.Service.Mediator;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class PutDataloadOnline : RequestHandler<PutDataloadOnline.Request, Tuple<Dataload, Alert>>
    {
        private static readonly ILog dataloadLogger = LogManager.GetLogger(ChatDataLoadsAppender.ConfigLabel);
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PutDataloadOnline(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<Dataload, Alert> Exec(string dataloadEventKey)
        {
            var dataload = _mediator.TryGetDataload(dataloadEventKey);
            Jurisdiction jurisdiction;
            try
            {
                if (dataload is null)
                {
                    return new Tuple<Dataload, Alert>(null, Alert.Failure("Dataload '" + dataloadEventKey + "' not found."));
                }

                dataloadLogger.Info("Preparing to put " + dataloadEventKey + " online as " + OrderType.GetFor(dataload.IsOneOff).Description + ".");

                jurisdiction = _mediator.GetJurisdiction(dataload.JurisdictionKey);
                if (!dataload.IsOneOff) // todo
                {
                    jurisdiction.DataLoadKey = dataload.Key;
                    dataload.Status = "Online as Primary";
                }
                else
                {
                    jurisdiction.OneOffDataLoadKey = dataload.Key;
                    dataload.Status = "Online as Secondary";
                }

                var result = _mediator.SaveToSqlServer(jurisdiction);
                if (!result.IsSuccess())
                {
                    return new Tuple<Dataload, Alert>(null, result);
                }

                if (dataload.VerifyLog is null)
                {
                    dataload.VerifyLog = new List<DataloadLogEntry>();
                }

                dataload.VerifyLog.Add(new DataloadLogEntry
                {
                    StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                    Name = "Put " + dataload.Status + " with key " + jurisdiction.DataLoadKey,

                    Source = "iMPACT",
                    EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                    Status = ProcessRunStatus.Completed.Description
                });

                result = _mediator.SaveToRavenDb(dataload);
                if (!result.IsSuccess())
                {
                    aeridyAndDevLogger.Error("Unable to put dataload event " + dataloadEventKey + " online as " + OrderType.GetFor(dataload.IsOneOff).Description + " -- " + result);
                    dataloadLogger.Info("Error putting dataload " + dataloadEventKey + " online: " + result);
                    return new Tuple<Dataload, Alert>(null, Alert.Failure("Error putting dataload online: " + result, 400));
                }
            }
            catch (Exception exception)
            {
                var message = "Error putting dataload event " + dataloadEventKey + " online";
                if (!(dataload is null))
                {
                    message += " as " + OrderType.GetFor(dataload.IsOneOff).Description;
                }

                aeridyAndDevLogger.Error(message, exception);
                dataloadLogger.Info(message);
                throw;
            }

            dataloadLogger.Info("Dataload " + dataloadEventKey + " is now online as " + OrderType.GetFor(dataload.IsOneOff).Description + " with key " + jurisdiction.DataLoadKey + ".");

            return new Tuple<Dataload, Alert>(dataload, Alert.Success("Dataload is now online as " + OrderType.GetFor(dataload.IsOneOff).Description + " with key " + jurisdiction.DataLoadKey + "."));
        }

        protected override Tuple<Dataload, Alert> Handle(Request request)
        {
            return Exec(request.DataloadEventKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<Dataload, Alert>>
        {
            public Request(string dataloadEventKey)
            {
                DataloadEventKey = dataloadEventKey;
            }

            public string DataloadEventKey { get; }
        }
    }

    [UsedImplicitly]
    public sealed class PutDataloadOnlineAsync : RequestHandler<PutDataloadOnlineAsync.Request, Notification<ResultType>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PutDataloadOnlineAsync(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Notification<ResultType> Handle(Request request)
        {
            var result = _mediator.Send(new PutDataloadOnline.Request(request.DataloadEventKey)).Result;
            return new Notification<ResultType>(result.Item2.ToNotification())
            {
                Item = result.Item2.IsError() ? ResultType.Error : ResultType.Processed
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IHaveMessagePriority
        {
            public Request(string dataloadEventKey)
            {
                DataloadEventKey = dataloadEventKey;
            }

            public string DataloadEventKey { get; }
            public MessagePriority Priority => MessagePriority.PutDataloadOnlineAsync;
        }
    }
}