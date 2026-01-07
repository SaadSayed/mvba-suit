using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;

using FileModel = SuitSystem.Core.Web.Actions.Reference.Mediator.FileModel;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UploadCommonDefendantFileAngular : RequestHandler<UploadCommonDefendantFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UploadCommonDefendantFileAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert UploadFile(string key, IHttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
        {
            var model = _mediator.TryGetEntryFromSession<FileModel>(key) ?? new FileModel();
            _mediator.Send(new RemoveEntryFromSession.Request(key));
            return _mediator.Send(new SaveCommonDefendantFile.Request(model, httpPostedFileBaseWrapper)).Result;
        }

        protected override Alert Handle(Request request)
        {
            return UploadFile(request.Key, request.File);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string key, IHttpPostedFileBaseWrapper file)
            {
                File = file;
                Key = key;
            }

            public IHttpPostedFileBaseWrapper File { get; }
            public string Key { get; }
        }
    }
}