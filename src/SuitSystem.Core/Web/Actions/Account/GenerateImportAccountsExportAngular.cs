using System.Linq;
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateImportAccountsExportAngular : RequestHandler<GenerateImportAccountsExportAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateImportAccountsExportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Jurisdiction jurisdiction, [CanBeNull] Hold hold, [CanBeNull] string requestAccountNumbers, [CanBeNull] string requestGeoNumbers)
        {

            var matchingAccountsModel = _mediator.Send(new GetImportAccountsMatchingAccounts.Request(jurisdiction, requestAccountNumbers, requestGeoNumbers, hold)).Result;
            var enterprisePropertyAccountIds = matchingAccountsModel.AccountInfo.Select(x => x.EnterprisePropertyAccountId).ToList();
            var accounts = _mediator.Send(new GetEnterprisePropertyAccountsInOrder.Request(enterprisePropertyAccountIds)).Result.ToList();
            foreach (var number in matchingAccountsModel.MissingNumbers)
            {
                var enterprisePropertyAccount = new EnterprisePropertyAccount
                {
                    JurisdictionKey = jurisdiction.Key,
                    AccountNumber = !string.IsNullOrEmpty(requestAccountNumbers) ? number : "",
                    GeoNumber = !string.IsNullOrEmpty(requestGeoNumbers) ? number : "",
                    MvbaOwner = new Owner
                    {
                        Name = "Accounts not found"
                    }
                };
                accounts.Add(enterprisePropertyAccount);
            }

            var reportFileName = _mediator.Send(new ExportAccountsToCsv.Request(accounts)).Result;
            if (!reportFileName.Item2.IsValid)
            {
                return Alert.Failure("Error generating Account Export - " + reportFileName, 500);
            }

            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadImportAccountsAngular.SessionKey, reportFileName.Item1, "Import Holds Account Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Jurisdiction.SelectedValue?.Key); // checked

            Hold hold = null;
            if (!(request.HoldType?.SelectedValue?.Key is null))
            {
                hold = _mediator.GetHold(request.HoldType.SelectedValue.Key); // checked
            }

            return Generate(jurisdiction, hold, request.AccountNumbers, request.GeoNumbers);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveImportAccountsSearchFields
        {
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey HoldType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public string AccountNumbers { get; set; }
            [TsNull]
            public string GeoNumbers { get; set; }
        }
    }
}