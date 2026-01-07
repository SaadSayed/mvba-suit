using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListOfficesAngular : RequestHandler<ListOfficesAngular.Request, ListModel<OfficeListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListOfficesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<OfficeListItemModel> GetOffices()
        {
            var offices = _mediator.GetAllOffices()
                .Select(GetOfficeListItemModel)
                .ToList();
            return new ListModel<OfficeListItemModel>(offices);
        }

        private static OfficeListItemModel GetOfficeListItemModel(Office x)
        {
            return new OfficeListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name
            };
        }

        protected override ListModel<OfficeListItemModel> Handle(Request request)
        {
            return GetOffices();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<OfficeListItemModel>>
        {
        }
    }
}