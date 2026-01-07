using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public sealed class JurisdictionHasDataloadKey : RequestHandler<JurisdictionHasDataloadKey.Request, bool>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public JurisdictionHasDataloadKey(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool HasDataloadKey(string jurisdictionKey)
        {
            if (jurisdictionKey is null)
            {
                return false;
            }

            var jurisdiction = _mediator.GetJurisdiction(jurisdictionKey);
            return jurisdiction.HasDataloadKey;
        }

        protected override bool Handle(Request request)
        {
            return HasDataloadKey(request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request([CanBeNull] string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            [CanBeNull]
            public string JurisdictionKey { get; }
        }
    }
}