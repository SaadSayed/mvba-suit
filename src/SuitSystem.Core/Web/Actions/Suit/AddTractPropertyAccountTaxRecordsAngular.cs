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

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class AddTractPropertyAccountTaxRecordsAngular : RequestHandler<AddTractPropertyAccountTaxRecordsAngular.Request, AddTaxRecordModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddTractPropertyAccountTaxRecordsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AddTaxRecordModel Add(TractPropertyAccount tractPropertyAccount, int taxYear)
        {

            return new AddTaxRecordModel
            {
                PropertyAccountId = tractPropertyAccount.Id,
                // ReSharper disable once PossibleInvalidOperationException
                TaxRecords = GetSubjurisdictionsToAddTaxes(tractPropertyAccount, taxYear).ToList()
            };
        }

        private static IEnumerable<TaxRecordAngularModel> GetSubjurisdictionsToAddTaxes(TractPropertyAccount propertyAccount, int addTaxRecordsForYear)
        {
            var addTaxRecords = new List<TaxRecordAngularModel>();
            if (addTaxRecordsForYear == 0)
            {
                return addTaxRecords;
            }

            var subjurisdictions = propertyAccount.Jurisdiction.ActiveSubjurisdictions.Where(x => x.IsSelectForProcessing);
            var subjurisdictionsWithCurrentYearTaxes = propertyAccount.TractTaxRecords.Where(x => x.TaxYear == addTaxRecordsForYear).Select(x => x.Subjurisdiction).Distinct().ToList();
            var subjurisdictionWithTaxes = propertyAccount.TractTaxRecords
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

            var tractPropertyAccount = _mediator.GetTractPropertyAccount(request.PropertyAccountId); // checked
            var taxYear = request.TaxYear.GetYear(); // checked

            return Add(tractPropertyAccount, taxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AddTaxRecordModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(TractPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";
        }
    }
}