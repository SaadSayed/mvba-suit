using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UploadFormsFileAngular : RequestHandler<UploadFormsFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UploadFormsFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            var formKey = request.FormKey;
            var model = _mediator.TryGetEntryFromSession<IHaveCreateFormsFileFields>(formKey);
            if (model is null)
            {
                return Alert.Failure("Cannot find file details in session");
            }
            _mediator.Send(new RemoveEntryFromSession.Request(formKey));
            return _mediator.Send(new SaveFormsBankFile.Request(model, request.HttpPostedFileBaseWrapper)).Result;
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