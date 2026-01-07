using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListReferenceFirmAttorneysAngular : RequestHandler<ListReferenceFirmAttorneysAngular.Request, ListModel<ReferenceFirmAttorneyListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListReferenceFirmAttorneysAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<ReferenceFirmAttorneyListItemModel> List()
        {
            var firms = _mediator.GetAllReferenceFirmAttorneys();
            return new ListModel<ReferenceFirmAttorneyListItemModel>
            {
                Items = firms
                    .Select(GetReferenceFirmAttorneyListItemModel)
                    .ToList()
            };
        }

        private ReferenceFirmAttorneyListItemModel GetReferenceFirmAttorneyListItemModel(RavenReferenceFirmAttorney x)
        {
            return new ReferenceFirmAttorneyListItemModel
            {
                Id = x.BarNumber,
                Name = x.Name,
                BarNumber = x.BarNumber,
                EmailAddress = x.EmailAddress,
                FirmLocation = GetFirmLocation(x.Locations[0])
            };
        }

        private string GetFirmLocation(string firmLocationControlNumber)
        {
            var firmLocation = _mediator.TryGetReferenceFirmLocation(new RavenControlNumber(firmLocationControlNumber));
            if (!(firmLocation is null))
            {
                var firm = _mediator.TryGetReferenceFirm(new RavenControlNumber(firmLocation.ReferenceFirmControlNumber));
                return $"${firm?.Name ?? ""}: ${firmLocation.LocationName}";
            }

            return "";
        }

        protected override ListModel<ReferenceFirmAttorneyListItemModel> Handle(Request request)
        {
            return List();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<ReferenceFirmAttorneyListItemModel>>
        {
        }
    }
}