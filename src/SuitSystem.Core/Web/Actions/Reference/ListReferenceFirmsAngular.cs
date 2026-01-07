using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListReferenceFirmsAngular : RequestHandler<ListReferenceFirmsAngular.Request, ListModel<ReferenceFirmListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListReferenceFirmsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<ReferenceFirmListItemModel> List()
        {
            var firms = _mediator.GetAllReferenceFirms();
            return new ListModel<ReferenceFirmListItemModel>
            {
                Items = firms
                    .Select(GetReferenceFirmListItemModel)
                    .ToList()
            };
        }

        private ReferenceFirmListItemModel GetReferenceFirmListItemModel(RavenReferenceFirm x)
        {
            return new ReferenceFirmListItemModel
            {
                Id = x.ControlNumber,
                Name = x.Name,
                ControlNumber = x.ControlNumber,
                Locations = GetLocations(x.ControlNumber).ToList()
            };
        }

        private IEnumerable<ReferenceFirmLocationListItemModel> GetLocations(string firmControlNumber)
        {
            var locations = _mediator.Send(new GetReferenceFirmLocations.Request(firmControlNumber)).Result;
            return locations.Select(x =>
            {
                var location = _mediator.Send(new ConvertToReferenceFirmLocationEditModel.Request(x)).Result;
                return new ReferenceFirmLocationListItemModel
                {
                    ControlNumber = x.ControlNumber,
                    LocationName = location.LocationName,
                    DisplayAddress = x.Address.ToInlineAddress(),
                    DisplayPhone = x.MainPhoneNumber?.ToString(),
                    DisplayFax = string.IsNullOrEmpty(x.FaxNumber?.Number) ? "" : "Fax: " + x.FaxNumber
                };
            });
        }

        protected override ListModel<ReferenceFirmListItemModel> Handle(Request request)
        {
            return List();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<ReferenceFirmListItemModel>>
        {
        }
    }
}