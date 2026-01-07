using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetEntitiesDropDownList : RequestHandler<GetEntitiesDropDownList.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetEntitiesDropDownList(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static KeyValue GetItem(Entity x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.Id, x.Key, x.ContractLongName);
        }

        protected override DropDownListModel Handle(Request request)
        {
            var dropDownListModel = new DropDownListModel
            {
                SelectedValue = GetItem(request.Entity),
                Values = _mediator.Send(new GetAllEntitiesOrderedByContractLongName.Request()).Result
                    .Where(x => x.Jurisdiction == request.Jurisdiction)
                    .Select(GetItem)
                    .ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(Entity entity, Jurisdiction jurisdiction)
            {
                Entity = entity;
                Jurisdiction = jurisdiction;
            }

            public Entity Entity { get; }
            public Jurisdiction Jurisdiction { get; }
        }
    }
}