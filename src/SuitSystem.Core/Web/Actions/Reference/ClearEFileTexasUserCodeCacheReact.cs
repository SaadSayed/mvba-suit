using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ClearEFileTexasUserCodeCacheReact : RequestHandler<ClearEFileTexasUserCodeCacheReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ClearEFileTexasUserCodeCacheReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override Alert Handle(Request request)
        {
            _mediator.GetCacheService().ClearCachedFiles("user");
            return Alert.Success("Cache cleared");
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
        }
    }
}