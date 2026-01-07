using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListAttorneysReact : RequestHandler<ListAttorneysReact.Request, ReactResponseListModel<AttorneyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListAttorneysReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<AttorneyReactModel> Handle(Request request)
        {
            var userIsAdmin = _mediator.CurrentUserPermissions().IsAdmin;
            var attorneys = _mediator.GetAllAttorneys()
                .Where(x => userIsAdmin || x.Active)
                .OrderBy(x => x.Name)
                .Select(GetAttorneyListItemModel)
                .ToList();
            return new ReactResponseListModel<AttorneyReactModel>(attorneys, Alert.Empty());
        }

        private AttorneyReactModel GetAttorneyListItemModel(Attorney attorney)
        {
            var attorneyModel = _mediator.Send(new ConvertToAttorneyReactModel.Request(attorney)).Result;
            return attorneyModel;
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<AttorneyReactModel>>
        {
        }
    }
}