using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GetEnterprisePropertyAccountDetailsAngular : RequestHandler<GetEnterprisePropertyAccountDetailsAngular.Request, EnterprisePropertyAccountModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEnterprisePropertyAccountDetailsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private EnterprisePropertyAccountModel ConvertToEnterprisePropertyAccountModel(PropertyAccountQueryModel queryModel)
        {
            var propertyAccount = _mediator.TryGetEnterprisePropertyAccount(queryModel.EnterprisePropertyAccountId); // checked in Handle()

            var month = _mediator.Send(new GetMonth.Request(queryModel.TaxCalculationMonth)).Result;
            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(queryModel)).Result;
            // ReSharper disable once AssignNullToNotNullAttribute
            var propertyAccountModel = _mediator.Send(new ConvertToEnterprisePropertyAccountModel.Request(propertyAccount, calculationDate)).Result;
            propertyAccountModel.Request.TaxCalculationMonth = _mediator.Send(new GetMonthsDropDownList.Request(month)).Result;
            propertyAccountModel.Request.TaxCalculationYear = queryModel.TaxCalculationYear;
            propertyAccountModel.EnterpriseUrl = GetEnterprisePropertyAccountDetailsLink(propertyAccount.EnterprisePropertyAccountId);
            var userPermissions = _mediator.CurrentUserPermissions();
            propertyAccountModel.CanEditAccountTaxes = userPermissions.ToEditAccountTaxes;
            return propertyAccountModel;
        }

        private EnterprisePropertyAccountModel Details(string enterprisePropertyAccountId, [CanBeNull] string taxCalculationMonthStr, [CanBeNull] string taxCalculationYearStr)
        {
            var propertyAccountQueryModel = GetSubstantialListQueryModel(enterprisePropertyAccountId, taxCalculationMonthStr, taxCalculationYearStr);
            var enterprisePropertyAccountModel = ConvertToEnterprisePropertyAccountModel(propertyAccountQueryModel);
            return enterprisePropertyAccountModel;
        }

        private static string GetEnterprisePropertyAccountDetailsLink(string enterprisePropertyAccountId)
        {
            return $"<a href='{Core.Constants.Routes.AccountDetails(enterprisePropertyAccountId)}' target='_enterprise' class='no-style'><i class='fa fa-edit'></i></a>";
        }

        private PropertyAccountQueryModel GetSubstantialListQueryModel(string enterprisePropertyAccountId, [CanBeNull] string taxCalculationMonthStr, [CanBeNull] string taxCalculationYearStr)
        {
            var currentDateTime = _mediator.CurrentDateTime();

            var taxCalculationYear = taxCalculationYearStr.TryGetYear();
            var taxCalculationMonth = taxCalculationMonthStr.TryGetMonth();
            return new PropertyAccountQueryModel
            {
                EnterprisePropertyAccountId = enterprisePropertyAccountId,
                TaxCalculationMonth = taxCalculationMonth ?? currentDateTime.Month,
                TaxCalculationYear = taxCalculationYear ?? currentDateTime.Year
            };
        }

        protected override EnterprisePropertyAccountModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new EnterprisePropertyAccountModel
                {
                    Alert = alert
                };
            }
            return Details(request.EnterprisePropertyAccountId, request.TaxCalculationMonth, request.TaxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<EnterprisePropertyAccountModel>
        {
            public Request()
            {
                // exists so json can map to this object when the controller action is called
            }

            public Request([NotNull] string enterprisePropertyAccountId, int? taxCalculationMonth = null, int? taxCalculationYear = null)
            {
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
                TaxCalculationMonth = taxCalculationMonth.HasValue ? taxCalculationMonth.ToString() : null;
                TaxCalculationYear = taxCalculationYear.HasValue ? taxCalculationYear.ToString() : null;
            }

            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
        }
    }
}