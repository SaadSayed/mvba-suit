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
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyPotentialClaimantJurisdictionsReact : RequestHandler<GetBankruptcyPotentialClaimantJurisdictionsReact.Request, ReactResponseListModel<JurisdictionReactModel>>
    {
        private readonly IAccumailService _accumailService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyPotentialClaimantJurisdictionsReact(
            IAccumailService accumailService,
            IMediator mediator)
        {
            _accumailService = accumailService;
            _mediator = mediator;
        }

        private ReactResponseListModel<JurisdictionReactModel> Get(BankruptcyCase bankruptcyCase)
        {
            var bankruptcyCaseClaimantJurisdictions = bankruptcyCase.Claimants.Select(x=>x.Jurisdiction).Distinct().ToHashSet();
            var existingClaimantJurisdictionIds = bankruptcyCaseClaimantJurisdictions.Select(x => x.Id);

            HashSet<County> selectedCounties;
            try
            {
                selectedCounties = bankruptcyCase.ActiveTracts
                    .SelectMany(x => x.BankruptcyPropertyAccounts)
                    .Select(x => x.Jurisdiction)
                    .Select(x => x.County)
                    .Concat(bankruptcyCase.Debtors
                        .Where(x=>!(x.Address is null))
                        .Select(x => x.Address.MapTo<Accumail.Common.AccuMail.AccuMailableAddress>())
                        .Select(x => _accumailService.GetAccumailedAddress(x))
                        .Where(x => x.Item2.IsValid && x.Item1.IsValid)
                        .Select(x => x.Item1.CountyName)
                        .Where(x => !string.IsNullOrEmpty(x))
                        .Distinct()
                        .Select(x => _mediator.Send(new TryGetCountyByKey.Request(County.CreateKey(x))).Result)
                        .Where(x => !(x is null)))
                    .ToHashSet();
            }
            catch (Exception exception)
            {
                return new ReactResponseListModel<JurisdictionReactModel>
                {
                    Alert = Alert.Failure(exception.Message, 500)
                };
            }

            var jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName().ToList();
            var jurisdictionsForCounty = _mediator.Send(new GetJurisdictionsForCounties.Request(jurisdictions, existingClaimantJurisdictionIds, selectedCounties)).Result.ToList();
            if (jurisdictionsForCounty.Count == 0)
            {
                // No Jurisdictions were found based on Debtor(s) and Property Account(s) in the Case
                // per Aeridy, this is a common situation so there shouldn't be an alert to the user
                return new ReactResponseListModel<JurisdictionReactModel>(new List<JurisdictionReactModel>(), Alert.Success(""));
            }
            var jurisdictionLookup = jurisdictions.ToDictionary(x => x.Key);
            var jurisdictionModels = jurisdictionsForCounty
                .Select(x => jurisdictionLookup[x.Key])
                .Where(x => !bankruptcyCaseClaimantJurisdictions.Contains(x))
                .Select(x => _mediator.Send(new ConvertToJurisdictionReactModel.Request(x)).Result)
                .ToList();

            jurisdictionsForCounty.ForEach(x => x.Selected = true);
            return new ReactResponseListModel<JurisdictionReactModel>(jurisdictionModels, Alert.Success(""));
        }

        protected override ReactResponseListModel<JurisdictionReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<JurisdictionReactModel>
                {
                    Alert = alert
                };
            }

            var bankruptcyCase = _mediator.GetBankruptcyCase(request.BankruptcyCaseId); // checked
            return Get(bankruptcyCase);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        public sealed class Request : IRequest<ReactResponseListModel<JurisdictionReactModel>>
        {
            public Request([NotNull] string bankruptcyCaseId)
            {
                BankruptcyCaseId = bankruptcyCaseId;
            }
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; }
        }
    }
}