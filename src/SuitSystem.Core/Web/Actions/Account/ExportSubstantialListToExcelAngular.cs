using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class ExportSubstantialListToExcelAngular : RequestHandler<ExportSubstantialListToExcelAngular.Request, Alert>
    {
        public const string AccountExportPath = nameof(ExportSubstantialListToExcelAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ExportSubstantialListToExcelAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Export(SubstantialListRequestModel request)
        {
            var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(request)).Result;
            if (queryModel is null)
            {
                return queryModelAlert;
            }

            request.PropertyAccountCount = int.MaxValue;

            Tuple<FileDownloadInfo, Notification> reportFileName;
            if (queryModel.ReportByAccountNumber)
            {
                IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccountsInOrder;
                // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                if (request.EnterprisePropertyAccountIds is null || request.EnterprisePropertyAccountIds.Count == 0)
                {
                    enterprisePropertyAccountsInOrder = _mediator.Send(new GetSubstantialListPropertyAccounts.Request(queryModel, request.PropertyAccountCount)).Result;
                }
                else
                {
                    enterprisePropertyAccountsInOrder = _mediator.GetEnterprisePropertyAccountsInOrder(request.EnterprisePropertyAccountIds);
                }

                reportFileName = _mediator.Send(new ExportAccountsToCsv.Request(enterprisePropertyAccountsInOrder, queryModel)).Result;
            }
            else
            {
                IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts;
                // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                if (request.EnterprisePropertyAccountIds is null || request.EnterprisePropertyAccountIds.Count == 0)
                {
                    enterprisePropertyAccounts = _mediator.Send(new GetPropertyOwnerAccountsForAccountExport.Request(queryModel)).Result;
                }
                else
                {
                    enterprisePropertyAccounts = _mediator.GetEnterprisePropertyAccountsInOrder(request.EnterprisePropertyAccountIds);
                }

                reportFileName = _mediator.Send(new ExportAccountsToCsv.Request(enterprisePropertyAccounts, queryModel)).Result;
            }

            if (!reportFileName.Item2.IsValid)
            {
                return Alert.Failure("Error generating Account Export - " + reportFileName, 500);
            }

            return _mediator.Send(new AddFileDownloadInfoToSession.Request(AccountExportPath, reportFileName.Item1, "Account Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Export(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}