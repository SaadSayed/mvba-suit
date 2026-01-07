using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class AddSuitTractTaxRecordsToBankruptcyPropertyAccountAngular : RequestHandler<AddSuitTractTaxRecordsToBankruptcyPropertyAccountAngular.Request, AddTaxRecordModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddSuitTractTaxRecordsToBankruptcyPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AddTaxRecordModel AddTaxRecords(BankruptcyPropertyAccount bankruptcyPropertyAccount, int taxYear)
        {
            return new AddTaxRecordModel
            {
                PropertyAccountId = bankruptcyPropertyAccount.Id,
                // ReSharper disable once PossibleInvalidOperationException
                TaxRecords = GetSubjurisdictionsToAddTaxes(bankruptcyPropertyAccount, taxYear).ToList()
            };
        }

        private static IEnumerable<TaxRecordAngularModel> GetSubjurisdictionsToAddTaxes(BankruptcyPropertyAccount propertyAccount, int addTaxRecordsForYear)
        {
            var addTaxRecords = new List<TaxRecordAngularModel>();
            if (addTaxRecordsForYear == 0)
            {
                return addTaxRecords;
            }

            var subjurisdictions = propertyAccount.Jurisdiction.ActiveSubjurisdictions.Where(x => x.IsSelectForProcessing);
            var subjurisdictionsWithCurrentYearTaxes = propertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear == addTaxRecordsForYear).Select(x => x.Subjurisdiction).Distinct().ToList();
            var subjurisdictionWithTaxes = propertyAccount.BankruptcyTaxRecords
                .Select(x => x.Subjurisdiction)
                .Except(subjurisdictionsWithCurrentYearTaxes)
                .Distinct()
                .OrderBy(x => x.DisplayOrderNumber)
                .ToList();
            var remainingSubjurisdictions = subjurisdictions.Except(subjurisdictionWithTaxes).Except(subjurisdictionsWithCurrentYearTaxes).ToList();
            addTaxRecords.AddRange(subjurisdictionWithTaxes.Select(subjurisdiction => GetTaxRecordModel2(addTaxRecordsForYear, subjurisdiction)));
            addTaxRecords.AddRange(remainingSubjurisdictions.Select(subjurisdiction => GetTaxRecordModel2(addTaxRecordsForYear, subjurisdiction)));
            return addTaxRecords;
        }

        private static TaxRecordAngularModel GetTaxRecordModel2(int addTaxRecordsForYear, Subjurisdiction subjurisdiction)
        {
            return new TaxRecordAngularModel
            {
                SubjurisdictionId = subjurisdiction.Id,
                SubjurisdictionName = subjurisdiction.ContractSortName,
                TaxYear = addTaxRecordsForYear,
                BaseTax = 0m,
                DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(addTaxRecordsForYear)
            };
        }

        protected override AddTaxRecordModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AddTaxRecordModel
                {
                    Alert = alert
                };
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.PropertyAccountId); // checked
            var taxYear = request.TaxYear.GetYear(); // checked

            return AddTaxRecords(bankruptcyPropertyAccount, taxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddTaxRecordModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";
        }
    }
}