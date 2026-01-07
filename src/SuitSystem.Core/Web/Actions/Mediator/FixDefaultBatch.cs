using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents.Linq;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class FixDefaultBatch : RequestHandler<FixDefaultBatch.Request>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public FixDefaultBatch(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        // ReSharper disable once SuggestBaseTypeForParameter
        private void Exec(RavenBatch batch)
        {
            var user = _mediator.CurrentUser();
            List<RavenBatch> myBatches;

            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var batches = session.Query<RavenBatch, BatchSearchIndex>()
                    .Where(x => x.OwnerLoginName == user.LoginName)
                    .OrderBy(x => x.Name);
                myBatches = session.GetAllFrom(batches).ToList();
            }

            string[] defaultBatchIds = null;
            if (myBatches.Any())
            {
                defaultBatchIds = myBatches
                    .Where(x => x.IsDefault)
                    .Where(x => x.Id != batch.Id)
                    .Select(x => x.Id)
                    .ToArray();
            }

            if (defaultBatchIds?.Any() == true)
            {
                foreach (var defaultBatch in myBatches.Where(x => x.IsDefault && x.Id != batch.Id))
                {
                    defaultBatch.IsDefault = false;
                    _mediator.Send(new SaveBatchInRavenDb.Request(defaultBatch)).Wait();
                    var ravenBatch = myBatches.FirstOrDefault(x => x.Id == defaultBatch.Id);
                    if (!(ravenBatch is null))
                    {
                        ravenBatch.IsDefault = false;
                    }
                }
            }
        }

        protected override void Handle(Request request)
        {
            Exec(request.DefaultBatch);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(RavenBatch defaultBatch)
            {
                DefaultBatch = defaultBatch;
            }

            public RavenBatch DefaultBatch { get; }
        }
    }
}