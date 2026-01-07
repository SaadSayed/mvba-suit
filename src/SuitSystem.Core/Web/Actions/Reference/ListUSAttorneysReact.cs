using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListUSAttorneysReact : RequestHandler<ListUSAttorneysReact.Request, ReactResponseListModel<USAttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListUSAttorneysReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<USAttorneyReactModel> Handle(Request request)
        {
            var usAttorneys = _mediator
                .GetAllUsAttorneys()
                .OrderBy(x => x.District)
                .ThenBy(x => x.Division)
                .Select(x => _mediator.Send(new ConvertToUsAttorneyReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<USAttorneyReactModel>(usAttorneys, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<USAttorneyReactModel>>
        {
        }
    }
}