using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateAccountSearchTaxRecordsInMapoutFormatAngular : RequestHandler<GenerateAccountSearchTaxRecordsInMapoutFormatAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAccountSearchTaxRecordsInMapoutFormatAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(IHaveSubstantialListSearchFieldsForExport request)
        {
            var (substantialListQueryModel, substantialListQueryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelOrAlert.Request(request)).Result;
            if (substantialListQueryModel is null)
            {
                return substantialListQueryModelAlert;
            }
            IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccountsInOrder;
            // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
            if (request.EnterprisePropertyAccountIds is null || request.EnterprisePropertyAccountIds.Count == 0)
            {
                enterprisePropertyAccountsInOrder = _mediator.Send(new GetSubstantialListPropertyAccounts.Request(substantialListQueryModel)).Result.ToList();
            }
            else
            {
                enterprisePropertyAccountsInOrder = _mediator.GetEnterprisePropertyAccountsInOrder(request.EnterprisePropertyAccountIds).ToList();
            }

            if (request.Jurisdiction.SelectedValue is null)
            {
                if (!enterprisePropertyAccountsInOrder.Any())
                {
                    return Alert.Failure("No accounts to download.");
                }
  
                var jurisdictionKey = enterprisePropertyAccountsInOrder.First().JurisdictionKey;
                request.Jurisdiction.SelectedValue = new SelectedValueWithKey { Key = jurisdictionKey };
            }

            var result = _mediator.Send(new WriteTaxRecordsInMapoutFormatCsv.Request(enterprisePropertyAccountsInOrder, request.Jurisdiction.SelectedValue?.Key)).Result;
            return result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveSubstantialListSearchFieldsForExport
        {
            public int PageNumber { get; set; }
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; }
            public IList<SelectedValueWithKey> Jurisdictions { get; set; } = new List<SelectedValueWithKey>();
            public string SearchName { get; set; }
            public string SearchAccountNumber { get; set; }
            public string SearchGeoNumber { get; set; }
            public bool IncludeZeroDue { get; set; }
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithId TaxCalculationMonth { get; set; }
            [TsNull]
            public string TaxCalculationYear { get; set; }
            public int PageSize { get; set; } = GetMenuModel.PageSize;
        }
    }
}