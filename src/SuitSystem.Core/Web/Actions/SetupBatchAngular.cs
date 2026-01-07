using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class SetupBatchAngular : RequestHandler<SetupBatchAngular.Request, BatchModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SetupBatchAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override BatchModel Handle(Request request)
        {
            var currentUser = _mediator.CurrentUser();
            return new BatchModel
            {
                DateCreated = _mediator.CurrentDateTime().DisplayAs_9_23_1976(),
                CreatedBy = currentUser.DisplayName,
                OwnedBy = currentUser.DisplayName,
                IsDefault = true
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchModel>
        {
        }
    }
}