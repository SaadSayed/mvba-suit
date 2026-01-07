using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseCanBeDeleted : RequestHandler<GetSuitCaseCanBeDeleted.Request, bool>
    {
        private readonly IMediator _mediator;

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSuitCaseCanBeDeleted(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private bool CanBeDeleted(Case @case)
        {
            if (_mediator.CurrentUserPermissions().IsAdmin)
            {
                return true;
            }

            if (@case.Tracts.SelectMany(tract => tract.SaleTracts).Any() || @case.SettingCases.Any())
            {
                return false;
            }

            if (@case.FileDate.HasValue)
            {
                return false;
            }

            var hasStatistics = _repository.ExecuteScalar(new CountStatisticsForCaseScalarQuery(@case)) > 0;
            if (hasStatistics)
            {
                return false;
            }

            var isInSale = !_mediator.Send(new GetSuitCaseNotInSalesOrSettings.Request(@case.Id)).Result;
            return !isInSale;
        }

        protected override bool Handle(Request request)
        {
            return CanBeDeleted(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}