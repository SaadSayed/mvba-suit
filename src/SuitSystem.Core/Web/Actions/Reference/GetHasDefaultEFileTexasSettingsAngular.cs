using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetHasDefaultEFileTexasSettingsAngular : RequestHandler<GetHasDefaultEFileTexasSettingsAngular.Request, bool>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetHasDefaultEFileTexasSettingsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool Has()
        {
            var defaultSettings = _mediator.TryGetEFileTexasSettings();
            var hasDefaultSettings = !(defaultSettings is null) && (defaultSettings.CountyId > 0 || defaultSettings.StateCourtId > 0);
            return hasDefaultSettings;
        }

        protected override bool Handle(Request request)
        {
            return Has();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
        }
    }
}