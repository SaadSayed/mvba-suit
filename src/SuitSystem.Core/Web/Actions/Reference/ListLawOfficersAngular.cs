using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListLawOfficersAngular : RequestHandler<ListLawOfficersAngular.Request, ListModel<LawOfficerListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListLawOfficersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<LawOfficerListItemModel> Handle(Request request)
        {
            var lawOfficers = _mediator.GetAllLawOfficers()
                .Where(x => !x.Inactive)
                .OrderBy(x => x.County.Name)
                .ThenBy(x => x.LawOfficerType.Description)
                .ThenBy(x => x.PrecinctNumber)
                .Select(x => _mediator.Send(new ConvertToLawOfficerListItemModel.Request(x)).Result)
                .ToList();
            return new ListModel<LawOfficerListItemModel>(lawOfficers);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<LawOfficerListItemModel>>
        {
        }
    }
}