using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Accumail;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyClaimantJurisdictionsAngular : RequestHandler<GetBankruptcyClaimantJurisdictionsAngular.Request, ClaimantInfoResponseAngularModel>
    {
        private readonly IAccumailService _accumailService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyClaimantJurisdictionsAngular(
            IAccumailService accumailService,
            IMediator mediator)
        {
            _accumailService = accumailService;
            _mediator = mediator;
        }

        private ClaimantInfoResponseAngularModel Get(BankruptcyCase bankruptcyCase)
        {

            var existingJurisdictionIds = bankruptcyCase.Claimants.Select(x => x.Jurisdiction.Id);

            HashSet<County> selectedCounties;
            try
            {
                selectedCounties = bankruptcyCase.ActiveTracts
                    .SelectMany(x => x.BankruptcyPropertyAccounts)
                    .Select(x => x.Jurisdiction)
                    .Select(x => x.County)
                    .Concat(bankruptcyCase.Debtors
                        .Select(x => x.Address.ToNonNull().MapTo<Accumail.Common.AccuMail.AccuMailableAddress>())
                        .Select(x => _accumailService.GetAccumailedAddress(x))
                        .Where(x => x.Item2.IsValid && x.Item1.IsValid)
                        .Select(x => x.Item1)
                        .Where(x => !string.IsNullOrEmpty(x.CountyName))
                        .Distinct()
                        .Select(x => _mediator.Send(new TryGetCountyByKey.Request(County.CreateKey(x.CountyName))).Result)
                        .Where(x => !(x is null)))
                    .ToHashSet();
            }
            catch (Exception exception)
            {
                return new ClaimantInfoResponseAngularModel
                {
                    Alert = Alert.Failure(exception.Message, 500)
                };
            }

            var jurisdictionsForCounty = _mediator.Send(new GetJurisdictionsForCounties.Request(_mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName(), existingJurisdictionIds, selectedCounties)).Result.ToList();
            if (jurisdictionsForCounty.Count == 0)
            {
                return new ClaimantInfoResponseAngularModel
                {
                    Alert = Alert.Failure("No Jurisdictions were found based on Debtor(s) and Property Account(s) in the Case")
                };
            }

            jurisdictionsForCounty.ForEach(x => x.Selected = true);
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
            return Get(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ClaimantInfoResponseAngularModel>
        {
            public Request(string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}