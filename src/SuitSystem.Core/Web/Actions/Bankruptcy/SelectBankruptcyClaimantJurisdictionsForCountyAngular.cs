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
    public sealed class SelectBankruptcyClaimantJurisdictionsForCountyAngular : RequestHandler<SelectBankruptcyClaimantJurisdictionsForCountyAngular.Request, ClaimantInfoResponseAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SelectBankruptcyClaimantJurisdictionsForCountyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ClaimantInfoResponseAngularModel Select(BankruptcyCase bankruptcyCase, IList<County> selectedCounties)
        {

            var existingJurisdictionIds = bankruptcyCase.Claimants.Select(x => x.Jurisdiction.Id);
            // get all jurisdictions for selected counties, order by jurisdiction name

            var jurisdictionsForCounty = _mediator.Send(new GetJurisdictionsForCounties.Request(_mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName(), existingJurisdictionIds, selectedCounties)).Result.ToList();
            return new ClaimantInfoResponseAngularModel
                {
                    JurisdictionsForCounty = jurisdictionsForCounty,
                    Alert = Alert.Success("")
                };
        }

        protected override ClaimantInfoResponseAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ClaimantInfoResponseAngularModel
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked

            var selectedCounties = new List<County>();
            foreach (var valueWithId in request.County.SelectedValues)
            {
                var county = _mediator.GetCounty(valueWithId.Id); // checked
                selectedCounties.Add(county);
            }

            return Select(bankruptcyCase, selectedCounties);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ClaimantInfoResponseAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public MultiSelectRequestModelHavingSelectedValuesWithId County { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
        }
    }
}