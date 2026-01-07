using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyClaimantJurisdictionsForCountiesReact : RequestHandler<GetBankruptcyClaimantJurisdictionsForCountiesReact.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyClaimantJurisdictionsForCountiesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel Select(IList<County> selectedCounties)
        {
            var jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName();
            var jurisdictionsForCounty = _mediator.Send(new GetJurisdictionsForCounties.Request(jurisdictions, new List<int>(), selectedCounties)).Result.Select(x=>new ListItem(x.Key, x.Value)).ToList();
            return new ListModel(jurisdictionsForCounty, Alert.Empty());
        }

        protected override ListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel
                {
                    Alert = alert
                };
            }

            var selectedCounties = new List<County>();
            foreach (var countyKey in request.Counties)
            {
                var county = _mediator.GetCounty(countyKey); // checked
                selectedCounties.Add(county);
            }

            return Select(selectedCounties);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ListModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeIdOrKey), ValidationFieldLabel("County")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> Counties { get; set; } = new List<string>();
        }
    }
}