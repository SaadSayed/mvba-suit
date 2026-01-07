using System;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class GetDataloadByKey : RequestHandler<GetDataloadByKey.Request, Dataload>
    {
        private static readonly ILog dataloadLogger = LogManager.GetLogger(ChatDataLoadsAppender.ConfigLabel);

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetDataloadByKey(
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbRepository = ravenDbRepository;
        }

        [CanBeNull]
        private Dataload LoadDataload(string dataloadKey)
        {
            if (dataloadKey.IsNullOrEmpty(true))
            {
                return null;
            }

            if (!dataloadKey.StartsWith("L"))
            {
                if (!dataloadKey.Equals(Jurisdiction.DataloadStatus_Offline, StringComparison.CurrentCultureIgnoreCase) &&
                    !dataloadKey.Equals(Jurisdiction.DataloadStatus_Purged, StringComparison.CurrentCultureIgnoreCase))
                {
                    dataloadLogger.Warn("dataload key (" + dataloadKey + ") should start with the capitalized jurisdiction key");
                }

                return null;
            }

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                // we do this instead of load because load uses the cache,
                // which can be out-of-date if this is called from web and
                // the dataload was updated by message processor, or vice versa
                return session
                    .Query<Dataload, DataloadSearchIndex>()
                    .Customize(x => x.NoCaching())
                    .Customize(x => x.NoTracking())
                    .Customize(x => x.WaitForNonStaleResults(TimeSpan.FromMinutes(1)))
                    .FirstOrDefault(x => x.Key == dataloadKey);
            }
        }

        protected override Dataload Handle(Request request)
        {
            return LoadDataload(request.DataloadKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Dataload>
        {
            public Request(string dataloadKey)
            {
                DataloadKey = dataloadKey;
            }

            public string DataloadKey { get; }
        }
    }
}