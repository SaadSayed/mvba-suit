using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateRavenCommonClaimsAgent : RequestHandler<PopulateRavenCommonClaimsAgent.Request, Alert>
    {
        private readonly IMediator _mediator;

        public PopulateRavenCommonClaimsAgent(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [NotNull]
        private Alert Convert([NotNull] RavenCommonClaimsAgent agent, [NotNull] IHavePopulateCommonClaimsAgentFields source)
        {
            if (!source.IsValidRavenObject<RavenCommonClaimsAgent>(out var alert))
            {
                return alert;
            }

            agent.AgentName = source.AgentName;
            agent.MailingAddress = _mediator.Send(new ConvertToRavenUsAddress.Request(source.MailingAddress)).Result;
            agent.ShippingAddress = _mediator.Send(new ConvertToRavenUsAddress.Request(source.ShippingAddress)).Result;
            agent.Phone = _mediator.Send(new ConvertToRavenPhone.Request(source.Phone)).Result;
            agent.Website = source.Website;

            return Alert.Empty();
        }

        [NotNull]
        protected override Alert Handle([NotNull] Request request)
        {
            return Convert(request.Agent, request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [NotNull]
            public RavenCommonClaimsAgent Agent { get; }
            [NotNull]
            public IHavePopulateCommonClaimsAgentFields Source { get; }

            public Request([NotNull] RavenCommonClaimsAgent agent, [NotNull] IHavePopulateCommonClaimsAgentFields source)
            {
                Agent = agent;
                Source = source;
            }
        }
    }
}