using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetCaseCanBeDeactivated : RequestHandler<GetCaseCanBeDeactivated.Request, bool>
    {
        private readonly IMediator _mediator;

        private readonly IRepository _repository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCaseCanBeDeactivated(
            IRepository repository,
            IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        private bool CanDeactivateCase()
        {
            return _mediator.CurrentUserPermissions().ToDeactivateCase;
        }

        private bool CanBeDeleted(Case @case)
        {
            if (@case.Tracts.SelectMany(tract => tract.SaleTracts).Any() || @case.SettingCases.Any())
            {
                return true;
            }

            if (@case.FileDate.HasValue)
            {
                return true;
            }

            return _repository.ExecuteScalar(new CountStatisticsForCaseScalarQuery(@case)) > 0;
        }

        protected override bool Handle(Request request)
        {
            var @case = request.Case;
            return @case.Id > 0 && !@case.Inactive && CanBeDeleted(@case) && CanDeactivateCase();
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