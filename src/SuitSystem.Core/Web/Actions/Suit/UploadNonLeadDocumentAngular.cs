using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UploadNonLeadDocumentAngular : RequestHandler<UploadNonLeadDocumentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UploadNonLeadDocumentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            var formKey = request.FormKey;
            var model = _mediator.TryGetEntryFromSession<IHaveAttachmentFields>(formKey);
            if (model is null)
            {
                return Alert.Failure("Could not find attachment info in session");
            }
            _mediator.Send(new RemoveEntryFromSession.Request(formKey));
            return _mediator.Send(new SaveNonLeadDocumentFiling.Request(model, request.HttpPostedFileBaseWrapper)).Result;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string formKey, HttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
            {
                FormKey = formKey;
                HttpPostedFileBaseWrapper = httpPostedFileBaseWrapper;
            }

            public string FormKey { get; }
            public HttpPostedFileBaseWrapper HttpPostedFileBaseWrapper { get; }
        }
    }
}