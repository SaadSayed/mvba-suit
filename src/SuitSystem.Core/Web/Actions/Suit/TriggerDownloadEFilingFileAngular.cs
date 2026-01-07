using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class TriggerDownloadEFilingFileAngular : RequestHandler<TriggerDownloadEFilingFileAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public TriggerDownloadEFilingFileAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            return UpdateSession(request);
        }

        private Alert UpdateSession(Request request)
        {
            _mediator.Send(new AddEntryToSession.Request(DownloadEFileTexasFilingEnvelopeAngular.FileDownloadKey, request.Model)).Wait();
            return Alert.Success("File is ready to be downloaded");
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(ModelWithIntId model)
            {
                Model = model;
            }

            [TsNotNull, NotNull]
            public ModelWithIntId Model { get; }
        }
    }
}