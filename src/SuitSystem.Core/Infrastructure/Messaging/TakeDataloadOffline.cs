using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class TakeDataloadOffline : RequestHandler<TakeDataloadOffline.Request, Notification>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TakeDataloadOffline(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Notification Take(string dataloadEventKey, Dataload dataload)
        {
            if (dataload is null)
            {
                dataload = _mediator.TryGetDataload(dataloadEventKey);
            }

            try
            {
                if (dataload is null)
                {
                    return Notification.ErrorFor("Dataload '" + dataloadEventKey + "' not found.");
                }

                var jurisdiction = _mediator.GetJurisdiction(dataload.JurisdictionKey);
                if (!dataload.IsOneOff)
                {
                    jurisdiction.DataLoadKey = Jurisdiction.DataloadStatus_Offline;
                }
                else
                {
                    jurisdiction.OneOffDataLoadKey = Jurisdiction.DataloadStatus_Offline;
                }

                var result = _mediator.SaveToSqlServer(jurisdiction);
                if (!result.IsSuccess())
                {
                    return result.ToNotification();
                }

                if (dataload.VerifyLog is null)
                {
                    dataload.VerifyLog = new List<DataloadLogEntry>();
                }

                dataload.VerifyLog.Add(new DataloadLogEntry
                {
                    StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                    Name = "Take dataload offline.",
                    Source = "iMPACT",
                    EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                    Status = ProcessRunStatus.Completed.Description
                });

                result = _mediator.SaveToRavenDb(dataload);
                if (!result.IsSuccess())
                {
                    aeridyAndDevLogger.Error("Unable to take dataload event " + dataloadEventKey + " offline as " + OrderType.GetFor(dataload.IsOneOff).Description + " -- " + result);
                    return Notification.ErrorFor("Error taking dataload " + dataloadEventKey + " offline: " + result);
                }
            }
            catch (Exception exception)
            {
                var message = "Error taking dataload event " + dataloadEventKey + " offline";
                if (!(dataload is null))
                {
                    message += " as " + OrderType.GetFor(dataload.IsOneOff).Description;
                }

                aeridyAndDevLogger.Error(message, exception);
                return Notification.ErrorFor("Error taking dataload offline: " + exception.Message);
            }

            return Notification.InfoFor("Dataload is now offline as " + OrderType.GetFor(dataload.IsOneOff).Description + ".");
        }

        protected override Notification Handle(Request request)
        {
            return Take(request.DataloadEventKey, request.Dataload);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(string dataloadEventKey, Dataload dataload = null)
            {
                DataloadEventKey = dataloadEventKey;
                Dataload = dataload;
            }

            public string DataloadEventKey { get; }
            public Dataload Dataload { get; }
        }
    }
}