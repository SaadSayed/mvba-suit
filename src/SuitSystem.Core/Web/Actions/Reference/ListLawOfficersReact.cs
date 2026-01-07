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
    public sealed class ListLawOfficersReact : RequestHandler<ListLawOfficersReact.Request, ReactResponseListModel<LawOfficerReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListLawOfficersReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<LawOfficerReactModel> Handle(Request request)
        {
            var lawOfficers = _mediator.GetAllLawOfficers()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.County.Name)
                .ThenBy(x => x.LawOfficerType.Description)
                .ThenBy(x => x.PrecinctNumber)
                .Select(x => _mediator.Send(new ConvertToLawOfficerReactModel.Request(x)).Result)
                .ToList();
            return new ReactResponseListModel<LawOfficerReactModel>(lawOfficers, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<LawOfficerReactModel>>
        {
        }
    }
}