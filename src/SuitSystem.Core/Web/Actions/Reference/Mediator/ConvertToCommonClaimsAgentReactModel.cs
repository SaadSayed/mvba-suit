using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToCommonClaimsAgentReactModel : RequestHandler<ConvertToCommonClaimsAgentReactModel.Request, CommonClaimsAgentReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToCommonClaimsAgentReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        private CommonClaimsAgentReactModel Convert([NotNull] RavenCommonClaimsAgent source)
        {
            var model = new CommonClaimsAgentReactModel(
                source.ControlNumber,
                source.AgentName,
                _mediator.Send(new ConvertToReactUsAddressModel.Request(source.MailingAddress)).Result,
                _mediator.Send(new ConvertToReactUsAddressModel.Request(source.ShippingAddress)).Result,
                _mediator.Send(new ConvertToReactPhoneModel.Request(source.Phone)).Result,
                source.Website,
                source.Inactive,
                RavenUsAddressExtensions.CanPrintLabel(source.MailingAddress));

            return model;
        }

        [NotNull]
        protected override CommonClaimsAgentReactModel Handle([NotNull] Request request)
        {
            return Convert(request.Agent);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonClaimsAgentReactModel>
        {
            public Request([NotNull] RavenCommonClaimsAgent firm)
            {
                Agent = firm;
            }

            [NotNull]
            public RavenCommonClaimsAgent Agent { get; }
        }
    }
}