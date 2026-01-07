using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.DropDownLists;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSettingSearchHelpAngular : RequestHandler<GetSettingSearchHelpAngular.Request, IList<string>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSettingSearchHelpAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<string> Get()
        {
            return _mediator.Send(new GetSettingSearchHelpStringListModel.Request()).Result.Values;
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