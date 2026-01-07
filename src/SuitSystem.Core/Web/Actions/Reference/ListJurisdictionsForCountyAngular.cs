using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListJurisdictionsForCountyAngular : RequestHandler<ListJurisdictionsForCountyAngular.Request, CountyJurisdictionModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListJurisdictionsForCountyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static CountyJurisdictionModel List(Jurisdiction jurisdiction)
        {
            var county = jurisdiction.County;
            var model = new CountyJurisdictionModel
            {
                Id = county.Id,
                JurisdictionName = jurisdiction.ContractSortName,
                Jurisdictions = county.CollectableJurisdictions
                    .Where(x => !x.Inactive)
                    .OrderBy(x => x.DisplayOrderNumber)
                    .Select(GetJurisdictionListItemModel)
                    .ToList()
            };
            return model;
        }

        private static JurisdictionListItemAngularModel GetJurisdictionListItemModel(Jurisdiction x)
        {
            return new JurisdictionListItemAngularModel
            {
                Key = x.Key,
                ContractSortName = x.ContractSortName,
                JurisdictionCode = x.JurisdictionCode,
                DisplayOrderNumber = x.DisplayOrderNumber
            };
        }

        protected override CountyJurisdictionModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CountyJurisdictionModel
                {
                    Alert = alert
                };
            }
            var jurisdiction = _mediator.GetJurisdiction(request.JurisdictionKey);
            return List(jurisdiction);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CountyJurisdictionModel>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string JurisdictionKey { get; }
        }
    }
}