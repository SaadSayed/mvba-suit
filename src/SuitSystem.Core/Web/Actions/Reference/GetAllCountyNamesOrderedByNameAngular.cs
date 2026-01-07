using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetAllCountyNamesOrderedByNameAngular : RequestHandler<GetAllCountyNamesOrderedByNameAngular.Request, IList<string>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllCountyNamesOrderedByNameAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public IList<string> Get()
        {
            return _mediator.GetAllCountiesForList(x => x.Name).Select(x => x.Name).ToList();
        }

        protected override IList<string> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<string>>
        {
        }
    }
}