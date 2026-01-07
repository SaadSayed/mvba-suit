using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Infrastructure.Messaging
{
    [UsedImplicitly]
    public sealed class MarkDataloadPurged : RequestHandler<MarkDataloadPurged.Request, Tuple<Dataload, Notification>>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkDataloadPurged(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Tuple<Dataload, Notification> Purge(string dataloadEventKey, Dataload dataload)
        {
            var notification = new Notification();
            if (dataload is null)
            {
                dataload = _mediator.TryGetDataload(dataloadEventKey);

                if (dataload is null)
                {
                    notification.Add(Notification.ErrorFor("Dataload '" + dataloadEventKey + "' not found."));
                    return new Tuple<Dataload, Notification>(null, notification);
                }
            }

            if (dataload.Status == "Purged")
            {
                notification.Add(Notification.InfoFor("Dataload '" + dataloadEventKey + "' was already purged."));
                return new Tuple<Dataload, Notification>(null, notification);
            }

            try
            {
                var jurisdiction = _mediator.GetJurisdiction(dataload.JurisdictionKey);
                if (!dataload.IsOneOff)
                {
                    if (jurisdiction.DataLoadFileName == dataload.FileName)
                    {
                        jurisdiction.DataLoadKey = Jurisdiction.DataloadStatus_Purged;
                        var result = _mediator.SaveToSqlServer(jurisdiction);
                        if (!result.IsSuccess())
                        {
                            notification.Add(result.ToNotification());
                            return new Tuple<Dataload, Notification>(null, notification);
                        }
                    }
                }
                else
                {
                    if (jurisdiction.OneOffDataLoadFileName == dataload.FileName)
                    {
                        jurisdiction.OneOffDataLoadKey = null;
                        var result = _mediator.SaveToSqlServer(jurisdiction);
                        if (!result.IsSuccess())
                        {
                            notification.Add(result.ToNotification());
                            return new Tuple<Dataload, Notification>(null, notification);
                        }
                    }
                }

                dataload.Status = "Purged";
                if (dataload.VerifyLog is null)
                {
                    dataload.VerifyLog = new List<DataloadLogEntry>();
                }

                dataload.VerifyLog.Add(new DataloadLogEntry
                {
                    Name = "Purged",
                    Source = "iMPACT",
                    StartTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                    EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss"),
                    Status = ProcessRunStatus.Completed.Description
                });

                _mediator.SaveToRavenDb(dataload);
            }
            catch (Exception exception)
            {
                notification.Add(Notification.ErrorFor("Error marking dataload " + dataloadEventKey + " purged - " + exception.Message));
                var message = "Error marking dataload " + dataloadEventKey + " purged";
                aeridyAndDevLogger.Error(message, exception);
                return new Tuple<Dataload, Notification>(null, notification);
            }

            notification.Add(Notification.InfoFor("Dataload " + dataloadEventKey + " is now purged."));
            return new Tuple<Dataload, Notification>(dataload, notification);
        }

        protected override Tuple<Dataload, Notification> Handle(Request request)
        {
            return Purge(request.DataloadEventKey, request.Dataload);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<Dataload, Notification>>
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