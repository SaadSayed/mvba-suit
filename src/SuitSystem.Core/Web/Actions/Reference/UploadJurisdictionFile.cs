using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UploadJurisdictionFile : RequestHandler<UploadJurisdictionFile.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UploadJurisdictionFile(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert UploadFile(string key, HttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
        {
            var model = _mediator.TryGetEntryFromSession<FileModel>(key) ?? new FileModel();
            _mediator.Send(new RemoveEntryFromSession.Request(key));
            return _mediator.Send(new SaveJurisdictionFile.Request(model, httpPostedFileBaseWrapper)).Result;
        }

        protected override Alert Handle(Request request)
        {
            return UploadFile(request.Key, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string key, HttpPostedFileBaseWrapper file)
            {
                File = file;
                Key = key;
            }

            public HttpPostedFileBaseWrapper File { get; }
            public string Key { get; }
        }
    }
}