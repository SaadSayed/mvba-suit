using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class CreateSuitPropertyAccountAngular : RequestHandler<CreateSuitPropertyAccountAngular.Request, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateSuitPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyPropertyAccountAngularModel> Save(Tract tract, Request request)
        {

            var tractPropertyAccount = new TractPropertyAccount
            {
                Tract = tract // could be null if creating from EnterprisePropertyAccount
            };
            tractPropertyAccount.Tract.TractPropertyAccounts.Add(tractPropertyAccount);

            EnterprisePropertyAccount enterprisePropertyAccount = null;
            if (!string.IsNullOrEmpty(request.EnterprisePropertyAccountId))
            {
                enterprisePropertyAccount = _mediator.GetEnterprisePropertyAccount(request.EnterprisePropertyAccountId); // checked
                var populatePropertyAccountAlert = _mediator.Send(new PopulateSuitTractPropertyAccount.Request(enterprisePropertyAccount, tractPropertyAccount)).Result;
                if (!populatePropertyAccountAlert.IsSuccess())
                {
                    return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, populatePropertyAccountAlert);
                }
            }

            var populateAlert = _mediator.Send(new PopulateSuitTractPropertyAccount.Request(request, tractPropertyAccount)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, populateAlert);
            }

            if (tractPropertyAccount.Tract.HasBeenDismissed)
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>
                {
                    Alert = Alert.Failure("Cannot save a tract property account that has been dismissed.")
                };
            }

            var propertyAccountsWithAccountNumber = tractPropertyAccount.Tract.Case.Tracts
                .Where(x => x != tractPropertyAccount.Tract)
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Select(x => x)
                .Where(x => (x.AccountNumber.Trim() ?? "") == (tractPropertyAccount.AccountNumber?.Trim() ?? ""))
                .ToList();

            if (propertyAccountsWithAccountNumber.Count > 0)
            {
                var tracts = propertyAccountsWithAccountNumber.Select(x => x.Tract.AccountNumber).Distinct().ToList().CombineAsEnglishSentence();
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>
                {
                    Alert = Alert.Failure($"Cannot save Property Account with Account Number {tractPropertyAccount.AccountNumber} as it already exists in other Tract(s) {tracts} in the case.")
                };
            }

            var alert = _mediator.SaveToSqlServer(tractPropertyAccount);
            alert = alert.BuildAlert<TractPropertyAccount>(Operation.Save);
            if (alert.IsSuccess())
            {
                var @case = tractPropertyAccount.Tract.Case;
                var parties = _mediator.Send(new ConvertToPartiesAction.Request(tractPropertyAccount)).Result;
                foreach (var party in parties)
                {
                    @case.Parties.Add(party);
                }

                _mediator.SaveToSqlServer(@case);

                if (!(enterprisePropertyAccount is null))
                {
                    _mediator.Send(new LinkAccountToSuit.Request(@case, enterprisePropertyAccount)).Wait();
                }
            }

            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(calculationDate, tractPropertyAccount)).Result;
            return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(model, alert);
        }

        protected override AngularResponseModel<BankruptcyPropertyAccountAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, alert);
            }

            Tract tract;
            if (request.TractId is null)
            {
                tract = new Tract();
            }
            else
            {
                tract = _mediator.GetTract(request.TractId); // checked
            }

            return Save(tract, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyPropertyAccountAngularModel>>, IHavePopulateSuitPropertyAccountFields
        {
            [TsNull, CanBeNull, ValidationType(typeof(Tract)), ValidationMapsToDomainObjectField(nameof(TractPropertyAccount.Tract), ignoreShouldHaveTsNotNullCheck:true)]
            public string TractId { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; }
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNull]
            public string GeoNumber { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
        }
    }
}