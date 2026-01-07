using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore;

using Raven.Client.Documents;
using Raven.Client.Documents.Commands.Batches;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class PurgeDataload : RequestHandler<PurgeDataload.Request, Tuple<Core.Service.EnterpriseData.Dataload, Notification>>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public PurgeDataload(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        private Tuple<Core.Service.EnterpriseData.Dataload, Notification> Purge(string dataloadEventKey, Core.Service.EnterpriseData.Dataload dataload)
        {
            if (dataload is null)
            {
                dataload = _mediator.TryGetDataload(dataloadEventKey);

                if (dataload is null)
                {
                    return new Tuple<Core.Service.EnterpriseData.Dataload, Notification>(null, Notification.ErrorFor("Dataload '" + dataloadEventKey + "' not found."));
                }
            }

            if (dataload.Status == "Purged")
            {
                return new Tuple<Core.Service.EnterpriseData.Dataload, Notification>(null, Notification.InfoFor("Dataload '" + dataloadEventKey + "' was already purged."));
            }

            var markPurgedResult = _mediator.Send(new MarkDataloadPurged.Request(dataloadEventKey, dataload)).Result;
            if (!markPurgedResult.Item2.IsValid)
            {
                return new Tuple<Core.Service.EnterpriseData.Dataload, Notification>(null, markPurgedResult.Item2);
            }

            var purgeEvent = dataload.VerifyLog?.FirstOrDefault(x => x.Name == "Purged");
            if (!(purgeEvent is null))
            {
                purgeEvent.Status = ProcessRunStatus.Running.Description;
                purgeEvent.EndTime = null;
                _mediator.SaveToRavenDb(dataload);
            }

            try
            {
                var numAccounts = 0;
                if (dataload.IsOneOff)
                {
                    List<string> existing;
                    using (var session = _ravenDbRepository.OpenSessionForQuery)
                    {
                        var query = session.Query<OneOffEnterprisePropertyAccount, OneOffPropertyAccountIndex>()
                            .Where(x => x.JurisdictionKey == dataload.JurisdictionKey)
                            .ProjectInto<PropertyAccountHashIndexRow>();
                        existing = session.GetAllFrom(query).Select(x => x.Key).ToList();
                    }

                    using (var session = _ravenDbRepository.OpenSessionForUpdate)
                    {
                        numAccounts = existing.Count;
                        foreach (var account in existing)
                        {
                            session.Advanced.Defer(new DeleteCommandData(
                                account.ToFullyQualifiedRavenDbId<OneOffEnterprisePropertyAccount>(),
                                null)
                            );
                        }

                        session.SaveChanges("purge dataload " + dataload.Id + " accounts");
                    }
                }

                if (!(purgeEvent is null))
                {
                    purgeEvent.Name = "Purged " + numAccounts + " accounts";
                    purgeEvent.Status = ProcessRunStatus.Completed.Description;
                }
            }
            catch (Exception exception)
            {
                if (!(purgeEvent is null))
                {
                    purgeEvent.Status = ProcessRunStatus.Error.Description;
                }

                var message = "Error purging dataload " + dataloadEventKey;
                aeridyAndDevLogger.Error(message, exception);
                return new Tuple<Core.Service.EnterpriseData.Dataload, Notification>(null, Notification.ErrorFor("Error purging dataload " + dataloadEventKey + ": " + exception.Message));
            }
            finally
            {
                if (!(purgeEvent is null))
                {
                    purgeEvent.EndTime = _mediator.CurrentDateTime().ToString("MM/dd/yyyy HH:mm:ss");
                    _mediator.SaveToRavenDb(dataload);
                }
            }

            return new Tuple<Core.Service.EnterpriseData.Dataload, Notification>(null, Notification.InfoFor("Dataload " + dataloadEventKey + " is now purged."));
        }

        protected override Tuple<Core.Service.EnterpriseData.Dataload, Notification> Handle(Request request)
        {
            return Purge(request.DataloadEventKey, request.Dataload);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<Core.Service.EnterpriseData.Dataload, Notification>>
        {
            public Request(string dataloadEventKey, Core.Service.EnterpriseData.Dataload dataload = null)
            {
                DataloadEventKey = dataloadEventKey;
                Dataload = dataload;
            }

            public string DataloadEventKey { get; }
            public Core.Service.EnterpriseData.Dataload Dataload { get; }
        }
    }
}