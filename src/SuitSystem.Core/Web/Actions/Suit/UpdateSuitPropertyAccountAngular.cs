using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class UpdateSuitPropertyAccountAngular : RequestHandler<UpdateSuitPropertyAccountAngular.Request, AngularResponseModel<BankruptcyPropertyAccountAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateSuitPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<BankruptcyPropertyAccountAngularModel> Save(TractPropertyAccount tractPropertyAccount, IHaveUpdateSuitPropertyAccountFields request)
        {
            if (tractPropertyAccount.Tract.HasBeenDismissed)
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>
                {
                    Alert = Alert.Failure("Cannot save a tract property account that has been dismissed.")
                };
            }

            var populateAlert = _mediator.Send(new PopulateSuitTractPropertyAccount.Request(request, tractPropertyAccount)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, populateAlert);
            }

            var alert = _mediator.SaveToSqlServer(tractPropertyAccount);
            if (alert.IsSuccess() && (request.TaxRecords?.Any() == true || request.AddTaxRecords?.Any() == true))
            {
                var addTaxesResult = SaveTaxes(tractPropertyAccount, request.AddTaxRecords);
                var saveTaxesResult = SaveTaxes(tractPropertyAccount, request.TaxRecords);

                var tract = tractPropertyAccount.Tract;
                var parties = _mediator.Send(new ConvertToPartiesAction.Request(tract)).Result;
                foreach (var party in parties)
                {
                    tract.Case.Parties.Add(party);
                }

                _mediator.SaveToSqlServer(tract.Case);

                if (addTaxesResult.IsError() && saveTaxesResult.IsError())
                {
                    Alert.Failure($"{addTaxesResult.Text}\n{saveTaxesResult.Text}");
                }
                else if (addTaxesResult.IsError())
                {
                    return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, addTaxesResult);
                }
                else if (saveTaxesResult.IsError())
                {
                    return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, saveTaxesResult);
                }
            }

            alert = alert.BuildAlert<TractPropertyAccount>(Operation.Save);
            var calculationDate = _mediator.CurrentTaxCalculationDate();
            var model = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(calculationDate, tractPropertyAccount)).Result;
            return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(model, alert);
        }

        private Alert SaveTaxes(TractPropertyAccount propertyAccount, IList<TaxRecordAngularModel> taxRecords)
        {
            if (taxRecords is null || !taxRecords.Any())
            {
                return Alert.Empty();
            }

            if (taxRecords.Select(x => x.BaseTax).All(x => x == 0))
            {
                return Alert.Failure("Base Taxes are all zero. No taxes are added.");
            }

            var errorSubjurisdictions = new HashSet<string>();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var seen = new HashSet<string>();
            foreach (var record in taxRecords)
            {
                if (record.BaseTax == 0 || record.IsSubTotal || record.IsTotal)
                {
                    continue;
                }
                if (!seen.Add(record.SubjurisdictionId + "|" + record.TaxYear + "|" + record.IsEstimate))
                {
                    var subjurisdiction = subjurisdictionCache.Get(record.SubjurisdictionId);
                    errorSubjurisdictions.Add(subjurisdiction.ContractSortName + " " + record.TaxYear + (record.IsEstimate ? " estimate" : ""));
                    continue;
                }
                var taxRecord = _mediator.Send(new ConvertToSuitCaseTractTaxRecord.Request(record, propertyAccount, subjurisdictionCache)).Result;
                if (taxRecord.Id == 0)
                {
                    propertyAccount.TractTaxRecords.Add(taxRecord);
                }

                var alert = _mediator.SaveToSqlServer(taxRecord);
                if (alert.IsSuccess())
                {
                    propertyAccount.TractTaxRecords.Add(taxRecord);
                }
                else
                {
                    errorSubjurisdictions.Add(taxRecord.Subjurisdiction.ContractSortName + " " + record.TaxYear + (record.IsEstimate ? " estimate" : ""));
                }
            }

            return errorSubjurisdictions.Count > 0
                ? Alert.Failure($"Some taxes failed to save: {errorSubjurisdictions.ToList().CombineAsEnglishSentence()}.")
                : Alert.Success("Property Account with tax records was successfully updated.");
        }

        protected override AngularResponseModel<BankruptcyPropertyAccountAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<BankruptcyPropertyAccountAngularModel>(null, alert);
            }

            var tractPropertyAccount = _mediator.GetTractPropertyAccount(request.Id); // checked

            return Save(tractPropertyAccount, request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<BankruptcyPropertyAccountAngularModel>>, IHaveUpdateSuitPropertyAccountFields
        {
            [TsNotNull]
            public string AccountNumber { get; set; } = "";
            [TsNull]
            public string GeoNumber { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey PropertyType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNotNull]
            public string Id { get; set; } = "";
            [TsNull]
            public IList<TaxRecordAngularModel> TaxRecords { get; set; }
            [TsNull]
            public IList<TaxRecordAngularModel> AddTaxRecords { get; set; }
        }
    }
}