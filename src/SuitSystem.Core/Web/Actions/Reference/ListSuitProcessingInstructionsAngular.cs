using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListSuitProcessingInstructionsAngular : RequestHandler<ListSuitProcessingInstructionsAngular.Request, SuitProcessingInstructionAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSuitProcessingInstructionsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitProcessingInstructionAngularModel GetSuitProcessingInstructions()
        {
            return new SuitProcessingInstructionAngularModel
            {
                Jurisdiction = _mediator.Send(new GetJurisdictionsForTaxCollectionThatAreActiveDropDownList.Request(includeOfflineStatus:false)).Result
            };
        }

        protected override SuitProcessingInstructionAngularModel Handle(Request request)
        {
            return GetSuitProcessingInstructions();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitProcessingInstructionAngularModel>
        {
        }
    }
}