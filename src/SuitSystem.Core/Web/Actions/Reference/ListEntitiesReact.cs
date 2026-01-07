using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListEntitiesReact : RequestHandler<ListEntitiesReact.Request, ReactResponseListModel<EntityReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListEntitiesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<EntityReactModel> Handle(Request request)
        {
            var entities = _mediator.Send(new GetAllEntitiesOrderedByContractLongName.Request()).Result.ToList();
            var models = entities
                .OrderBy(x => x.ContractLongName)
                .Select(GetEntityListItemModel)
                .ToList();
            return new ReactResponseListModel<EntityReactModel>(models, Alert.Empty());
        }

        private EntityReactModel GetEntityListItemModel(Entity x)
        {
            return _mediator.Send(new ConvertToEntityReactModel.Request(x)).Result;
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<EntityReactModel>>
        {
        }
    }
}