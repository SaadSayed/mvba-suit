using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListSuitProcessingInstructionsReact : RequestHandler<ListSuitProcessingInstructionsReact.Request, ReactResponseListModel<SuitProcessingInstructionReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSuitProcessingInstructionsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<SuitProcessingInstructionReactModel> Get()
        {
            var items = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
                .Select(x => _mediator.Send(new GetSuitProcessingInstructionReact.Request(x)).Result)
                .Select(x => x.Item)
                .ToList();
            return new ReactResponseListModel<SuitProcessingInstructionReactModel>(items, Alert.Empty());
        }

        protected override ReactResponseListModel<SuitProcessingInstructionReactModel> Handle(Request request)
        {
            return Get();
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<SuitProcessingInstructionReactModel>>
        {
        }
    }
}