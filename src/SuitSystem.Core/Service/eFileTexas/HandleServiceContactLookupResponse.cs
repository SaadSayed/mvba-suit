using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using TexasCourtFiling.Domain.eFileTexas.Messages;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class HandleServiceContactLookupResponse : RequestHandler<HandleServiceContactLookupResponse.Request, Tuple<bool, Notification>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public HandleServiceContactLookupResponse(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        private Tuple<bool,Notification> Handle([NotNull] IHaveErrors response, [NotNull] string personInfo)
        {
            return _mediator.Send(new HandleFirmServiceResponseWithSinglePossibleErrorText.Request(response, "Service Contact lookup for " + personInfo)).Result;
        }

        protected override Tuple<bool, Notification> Handle(Request request)
        {
            return Handle(request.Response, request.PersonInfo);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Tuple<bool, Notification>>
        {
            public Request([NotNull] IHaveErrors response, [NotNull] string personInfo)
            {
                Response = response;
                PersonInfo = personInfo;
            }

            [NotNull]
            public IHaveErrors Response { get; }
            [NotNull]
            public string PersonInfo { get; }
        }
    }
}