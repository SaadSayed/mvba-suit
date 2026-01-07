using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateAccountExportToCsvAngular : RequestHandler<GenerateAccountExportToCsvAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateAccountExportToCsvAngular(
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
                enterprisePropertyAccountsInOrder = _mediator.Send(new GetSubstantialListPropertyAccounts.Request(substantialListQueryModel)).Result;
            }
            else
            {
                enterprisePropertyAccountsInOrder = _mediator.GetEnterprisePropertyAccountsInOrder(request.EnterprisePropertyAccountIds);
            }

            var reportFileName = _mediator.Send(new ExportAccountsToCsv.Request(enterprisePropertyAccountsInOrder, substantialListQueryModel)).Result;
            if (!reportFileName.Item2.IsValid)
            {
                return Alert.Failure("Error generating Account Export - " + reportFileName, 500);
            }

            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadAccountExport.SessionKey, reportFileName.Item1, "Account Export")).Result;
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