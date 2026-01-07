using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class PrepareToDownloadFile : RequestHandler<PrepareToDownloadFile.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PrepareToDownloadFile(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Save(Request request)
        {
            _mediator.Send(new AddEntryToSession.Request(request.Key, request.Model)).Wait();
            return Alert.Success("File is ready to be downloaded");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string key, FileDownloadModel2 model)
            {
                Key = key;
                Model = model;
            }

            [TsNotNull, NotNull]
            public string Key { get; }
            [TsNotNull, NotNull]
            public FileDownloadModel2 Model { get; }
        }
    }
}