using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetCountiesMultiSelect : RequestHandler<GetCountiesMultiSelect.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCountiesMultiSelect(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override MultiSelectModel Handle(Request request)
        {
            return new MultiSelectModel
            {
                Values = _mediator.Send(new GetCountiesDropDownList.Request()).Result.Values
            };
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
        }
    }
}