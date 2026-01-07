using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class ImportAccountsUploadFileAngular : RequestHandler<ImportAccountsUploadFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public ImportAccountsUploadFileAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            var model = _mediator.TryGetEntryFromSession<ImportAccountsModel>(request.FileKey) ?? new ImportAccountsModel();
            _mediator.Send(new RemoveEntryFromSession.Request(request.FileKey));
            return _mediator.Send(new ImportAccountsFromFile.Request(model, request.HttpPostedFileBaseWrapper)).Result;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string fileKey, HttpPostedFileBaseWrapper httpPostedFileBaseWrapper)
            {
                FileKey = fileKey;
                HttpPostedFileBaseWrapper = httpPostedFileBaseWrapper;
            }

            public string FileKey { get; }
            public HttpPostedFileBaseWrapper HttpPostedFileBaseWrapper { get; }
        }
    }
}