using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.DropDownLists;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSaleSearchHelpAngular : RequestHandler<GetSaleSearchHelpAngular.Request, IEnumerable<string>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSaleSearchHelpAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<string> Get()
        {
            return _mediator.Send(new GetSaleSearchHelpStringListModel.Request()).Result.Values;
        }

        protected override IEnumerable<string> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<string>>
        {
        }
    }
}