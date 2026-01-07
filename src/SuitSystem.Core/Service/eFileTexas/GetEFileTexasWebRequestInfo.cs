using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Extensions;

using TexasCourtFiling.Domain.eFileTexas.Messages;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class GetEFileTexasWebRequestInfo : RequestHandler<GetEFileTexasWebRequestInfo.Request, IHaveWebRequestInfo>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasWebRequestInfo(IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override IHaveWebRequestInfo Handle(Request request)
        {
            return new EFileTexasMessageHeaders
            {
                UserCredentials = request.UserCredentials,
                UsLegalProBaseUrl = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.USLegalProBaseUrl),
                UsLegalProClientToken = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.USLegalProClientToken),
                MvbaNfrcUrl = _mediator.GetApplicationConfigurationSetting(ApplicationConfigurationKeys.eFileTexas.MvbaNfrcUrlForUSLegalPro)
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IHaveWebRequestInfo>
        {
            public Request(IHaveUserCredentials userCredentials)
            {
                UserCredentials = userCredentials;
            }

            public IHaveUserCredentials UserCredentials { get; }
        }
    }
}