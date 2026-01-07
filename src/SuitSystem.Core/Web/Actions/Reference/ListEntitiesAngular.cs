using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListEntitiesAngular : RequestHandler<ListEntitiesAngular.Request, ListModel<EntityListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListEntitiesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<EntityListItemModel> Handle(Request request)
        {
            var entities = _mediator.Send(new GetAllEntitiesOrderedByContractLongName.Request()).Result.ToList();
            var entityLookup = entities.GroupBy(x => x.ContractLongName).ToDictionary(x => x.Key, x => x.Count());
            var users = entities
                .OrderBy(x => x.ContractLongName)
                .Select(x => GetEntityListItemModel(x, entityLookup))
                .ToList();
            return new ListModel<EntityListItemModel>(users);
        }

        private static EntityListItemModel GetEntityListItemModel(Entity x, IReadOnlyDictionary<string, int> entityLookup)
        {
            return new EntityListItemModel
            {
                Id = x.Id.ToString(),
                Name = entityLookup[x.ContractLongName] == 1 ? x.ContractLongName : x.ContractLongName + " (" + x.Jurisdiction.ContractSortName + ")"
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<EntityListItemModel>>
        {
        }
    }
}