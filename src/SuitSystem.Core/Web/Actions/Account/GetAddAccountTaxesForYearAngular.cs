using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GetAddAccountTaxesForYearAngular : RequestHandler<GetAddAccountTaxesForYearAngular.Request, PropertyAccountTaxDataAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAddAccountTaxesForYearAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private PropertyAccountTaxDataAngularModel AddTaxes(Request request)
        {
            var addTaxYear = request.AddTaxYear.GetYear();

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            var taxData = BuildAddTaxesSection(addTaxYear, enterprisePropertyAccount);
            return taxData;
        }

        private PropertyAccountTaxDataAngularModel BuildAddTaxesSection(int taxYear, EnterprisePropertyAccount enterprisePropertyAccount)
        {
            var jurisdiction = _mediator.GetJurisdiction(enterprisePropertyAccount.JurisdictionKey);
            var subjurisdictions = jurisdiction.Subjurisdictions
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => _mediator.ToSubjurisdictionModel(x)).ToList();

            var taxData = new PropertyAccountTaxDataAngularModel();
            foreach (var subjurisdictionModel in subjurisdictions)
            {
                var subjurisdiction = subjurisdictionModel;
                var taxRecord = enterprisePropertyAccount.TaxRecords.FirstOrDefault(x => x.SubjurisdictionKey == subjurisdiction.Key && x.TaxYear == taxYear);
                if (!(taxRecord is null))
                {
                    continue;
                }

                var uncollectibleType = CancelIndicatorType.GetDefault();
                var splitPayType = PaidIndicatorType.GetDefault();
                var rollBackIndicatorType = RollbackIndicatorType.GetDefault();
                var propertyAccountTaxRecordModel = new PropertyAccountTaxRecordModel
                {
// ReSharper disable once PossibleNullReferenceException
                    UncollectibleType = GetCancelIndicatorTypesDropDownList.GetItem(uncollectibleType).ToKeyValue(),
// ReSharper disable once PossibleNullReferenceException
                    SplitPayType = GetPaidIndicatorTypesDropDownList.GetItem(splitPayType).ToKeyValue(),
// ReSharper disable once PossibleNullReferenceException
                    RollbackIndicator = GetRollbackIndicatorTypesDropDownList.GetItem(rollBackIndicatorType).ToKeyValue(),
                    Subjurisdiction = subjurisdictionModel,
                    TaxYear = taxYear,
                    DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(taxYear),
                    DisplayDelinquencyDate = DateTimeExtensions.GetDelinquencyDate(taxYear).DisplayAs_9_23_1976()
                };
                taxData.NewItems.Add(propertyAccountTaxRecordModel);
            }

            return taxData;
        }

        protected override PropertyAccountTaxDataAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new PropertyAccountTaxDataAngularModel
                {
                    Alert = alert
                };
            }
            return AddTaxes(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<PropertyAccountTaxDataAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string AddTaxYear { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
        }
    }
}