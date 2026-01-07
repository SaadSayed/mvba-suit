using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.Mediator
{
    [UsedImplicitly]
    public sealed class RemoveDeletedCasesFromRavenAndList : RequestHandler<RemoveDeletedCasesFromRavenAndList.Request, int>
    {
        private static readonly ILog Logger = LogManager.GetLogger(ChatMessageProcessorAppender.ConfigLabel);

        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public RemoveDeletedCasesFromRavenAndList(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private int RemoveDeleted(ICollection<RavenSuitCase> suitCases)
        {
            var deleted = suitCases.Where(x => null == _mediator.TryGetSuitCase(x.CaseId)).ToList();
            if (!deleted.Any())
            {
                return 0;
            }

            foreach (var @case in deleted)
            {
                suitCases.Remove(@case);
                _ravenDbSaveService.Delete<RavenSuitCase>(@case.Id);
                Logger.Info("Removed suit " + @case.ControlNumber + " from RavenDB because it isn't in SQL Server.");
            }

            return deleted.Count;
        }

        protected override int Handle(Request request)
        {
            return RemoveDeleted(request.Cases);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<int>
        {
            public ICollection<RavenSuitCase> Cases { get; }

            public Request(ICollection<RavenSuitCase> cases)
            {
                Cases = cases;
            }
        }
    }
}