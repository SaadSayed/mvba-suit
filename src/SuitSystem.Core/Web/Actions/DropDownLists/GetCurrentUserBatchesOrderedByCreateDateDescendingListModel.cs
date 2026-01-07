using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using Raven.Client.Documents;
using Raven.Client.Documents.Linq;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCurrentUserBatchesOrderedByCreateDateDescendingListModel : RequestHandler<GetCurrentUserBatchesOrderedByCreateDateDescendingListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCurrentUserBatchesOrderedByCreateDateDescendingListModel(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static ListItem GetItem(BatchRow x)
        {
            if (x is null)
            {
                return new ListItem();
            }

            return new ListItem(x.BatchId, x.Name);
        }

        private IEnumerable<BatchRow> GetBatchRows(User user)
        {
            using (var session = _ravenDbRepository.OpenSessionForQuery)
            {
                var query = _ravenDbRepository
                    .Query<BatchRow, BatchSearchIndex>(session)
                    .Where(x => x.OwnerLoginName == user.LoginName)
                    .ProjectInto<BatchRow>();

                var batchRows = query.ToList().OrderByDescending(x => x.DateCreated);
                return batchRows;
            }
        }

        protected override ListModel Handle(Request request)
        {
            var user = _mediator.CurrentUser();
            var batches = GetBatchRows(user);

            return new ListModel(batches.Select(GetItem));
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}