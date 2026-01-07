using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListAttorneysAngular : RequestHandler<ListAttorneysAngular.Request, ListModel<AttorneyListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListAttorneysAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<AttorneyListItemModel> Handle(Request request)
        {
            var userIsAdmin = _mediator.CurrentUserPermissions().IsAdmin;
            var attorneys = _mediator.GetAllAttorneys()
                .Where(x => userIsAdmin || x.Active)
                .OrderBy(x => x.Name)
                .Select(GetAttorneyListItemModel)
                .ToList();
            return new ListModel<AttorneyListItemModel>(attorneys);
        }

        private static AttorneyListItemModel GetAttorneyListItemModel(Attorney x)
        {
            return new AttorneyListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name,
                BarNumber = x.BarNumber
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<AttorneyListItemModel>>
        {
        }
    }
}