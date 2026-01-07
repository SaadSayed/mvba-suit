using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetCaseCoPlaintiffsWithoutAmounts : RequestHandler<GetCaseCoPlaintiffsWithoutAmounts.Request, IEnumerable<CommonCoPlaintiff>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCaseCoPlaintiffsWithoutAmounts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<CommonCoPlaintiff> Get(Tract tract)
        {
            var @case = _mediator.GetSuitCase(tract.Case.Id);
            var tractCoPlaintiffs = tract.TractCoPlaintiffs.Select(x => x.CommonCoPlaintiff).ToList();
            return @case.CoPlaintiffs.Select(x => x.CoPlaintiff).Except(tractCoPlaintiffs);
        }

        private static IEnumerable<CommonCoPlaintiff> Get(Case @case)
        {
            return @case.CoPlaintiffs.Select(x => x.CoPlaintiff);
        }

        protected override IEnumerable<CommonCoPlaintiff> Handle(Request request)
        {
            return request.Tract is null ? Get(request.Case) : Get(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<CommonCoPlaintiff>>
        {
            public Request([NotNull] Case @case, [CanBeNull] Tract tract = null)
            {
                Case = @case;
                Tract = tract;
            }

            public Tract Tract { get; }
            public Case Case { get; }
        }
    }
}