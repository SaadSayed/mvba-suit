using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListJurisdictionsReact : RequestHandler<ListJurisdictionsReact.Request, ReactResponseListModel<JurisdictionReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListJurisdictionsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<JurisdictionReactModel> List()
        {
            var allJurisdictions = _mediator.GetAllJurisdictions();

            var jurisdictions = allJurisdictions
                .Select(x=>_mediator.Send(new ConvertToJurisdictionReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<JurisdictionReactModel>(jurisdictions, Alert.Empty());
        }

        protected override ReactResponseListModel<JurisdictionReactModel> Handle(Request request)
        {
            return List();
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<JurisdictionReactModel>>
        {
        }
    }
}