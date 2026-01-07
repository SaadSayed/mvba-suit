using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetRavenCaseCanBeDeleted : RequestHandler<GetRavenCaseCanBeDeleted.Request, bool>
    {
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetRavenCaseCanBeDeleted(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private bool Get(RavenSuitCase @case)
        {
            var hasStatistics = _repository.ExecuteScalar(new CountStatisticsForCaseScalarQuery(@case)) > 0;
            var isInSale = !_mediator.Send(new GetSuitCaseNotInSalesOrSettings.Request(@case.CaseId)).Result;
            return !(@case.DateFiled.HasValue || hasStatistics || isInSale);
        }

        protected override bool Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(RavenSuitCase @case)
            {
                Case = @case;
            }

            public RavenSuitCase Case { get; }
        }
    }
}