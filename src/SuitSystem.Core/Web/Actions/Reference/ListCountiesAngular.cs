using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListCountiesAngular : RequestHandler<ListCountiesAngular.Request, ListModel<CountyListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListCountiesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ListModel<CountyListItemModel> Handle(Request request)
        {
            var counties = _mediator.GetAllCountiesForList(x => x.Name)
                .Select(GetCountyListItemModel)
                .ToList();
            return new ListModel<CountyListItemModel>(counties);
        }

        private static CountyListItemModel GetCountyListItemModel(RavenCounty x)
        {
            return new CountyListItemModel
            {
                Id = x.CountyId.ToString(),
                Name = x.Name
            };
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<CountyListItemModel>>
        {
        }
    }
}