using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SortBatchesAngular : RequestHandler<SortBatchesAngular.Request, BatchListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SortBatchesAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override BatchListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchListModel
                {
                    Alert = alert
                };
            }
            var model = new BatchSortModel
            {
                SearchTerm = request.SearchTerm,
                OrderByDescending = request.OrderByDescending,
                SortBy = request.SortBy
            };
            return _mediator.Send(new ListBatchesForUserAngular.Request(model)).Result;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchListModel>
        {
            [TsNull, CanBeNull]
            public string SearchTerm { get; set; }
            public bool OrderByDescending { get; set; }
            [TsNull, CanBeNull, ValidationType(typeof(BatchesSortBy))]
            public string SortBy { get; set; }
        }
    }
}