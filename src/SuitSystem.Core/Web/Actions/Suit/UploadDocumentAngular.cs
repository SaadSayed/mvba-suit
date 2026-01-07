using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UploadDocumentAngular : RequestHandler<UploadDocumentAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UploadDocumentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            var formKey = request.FormKey;
            var model = _mediator.TryGetEntryFromSession<AddNewFileModel>(formKey) ?? new AddNewFileModel();
            _mediator.Send(new RemoveEntryFromSession.Request(formKey));
            return _mediator.Send(new SaveUploadedFile.Request(model, request.HttpPostedFileBaseWrapper)).Result;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string formKey, IHttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
            {
                FormKey = formKey;
                HttpPostedFileBaseWrapper = httpPostedFileBaseWrapper;
            }

            public string FormKey { get; }
            public IHttpPostedFileBaseWrapper HttpPostedFileBaseWrapper { get; }
        }
    }
}