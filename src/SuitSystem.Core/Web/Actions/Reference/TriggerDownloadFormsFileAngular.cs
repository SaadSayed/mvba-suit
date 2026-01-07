using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class TriggerDownloadFormsFileAngular : RequestHandler<TriggerDownloadFormsFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public TriggerDownloadFormsFileAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            _mediator.Send(new AddEntryToSession.Request(DownloadFormBankFileAngular.FileDownloadKey, request.Model)).Wait();
            return Alert.Success("File is ready to be downloaded");
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(FileDownloadModel2 model)
            {
                Model = model;
            }

            [TsNotNull, NotNull]
            public FileDownloadModel2 Model { get; }
        }
    }
}