using System.Linq;
using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GetImportAccountsAndCreateBatchAngular : RequestHandler<GetImportAccountsAndCreateBatchAngular.Request, ImportAccountsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetImportAccountsAndCreateBatchAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ImportAccountsModel ImportAndCreateBatch(Jurisdiction jurisdiction, Hold hold, string requestAccountNumbers, string requestGeoNumbers, string requestBatchName)
        {
            var result = _mediator.Send(new GetImportAccountsMatchingAccounts.Request(jurisdiction, requestAccountNumbers, requestGeoNumbers, hold)).Result;
            if (string.IsNullOrEmpty(requestBatchName))
            {
                var count = result.AccountInfo.Count;
                result.Alert = Alert.Success($"{count} matching accounts found");
                return result;
            }
            var enterprisePropertyAccountIds = result.AccountInfo.Select(x => x.Key).ToList();

            foreach (var enterprisePropertyAccountId in enterprisePropertyAccountIds)
            {
                var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountId);
                if (enterprisePropertyAccount is null)
                {
                    return new ImportAccountsModel
                    {
                        Alert = Alert.GetIdInvalidForTypeAlert<EnterprisePropertyAccount>(enterprisePropertyAccountId)
                    };
                }
            }

            var batchModel = new ImportAccountsBatchModel
                {
                    BatchName = requestBatchName,
                    EnterprisePropertyAccountIds = enterprisePropertyAccountIds
                };

            result.Alert = _mediator.Send(new CreateBatchFromImportedAccounts.Request(batchModel)).Result;
            return result;
        }

        protected override ImportAccountsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ImportAccountsModel
                {
                    Alert = alert
                };
            }

            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Jurisdiction.SelectedValue?.Key); // checked

            Hold hold = null;
            if (!(request.HoldType?.SelectedValue?.Key is null))
            {
                hold = _mediator.GetHold(request.HoldType.SelectedValue.Key); // checked
            }
            return ImportAndCreateBatch(jurisdiction, hold, request.AccountNumbers, request.GeoNumbers, request.BatchName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ImportAccountsModel>, IHaveImportAccountsSearchFields
        {
            [TsNull, CanBeNull]
            public string BatchName { get; set; }
            [TsNotNull]
            public DropDownListRequestModelHavingSelectedValueWithKey Jurisdiction { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            [TsNull]
            public DropDownListRequestModelHavingSelectedValueWithKey HoldType { get; set; } = new DropDownListRequestModelHavingSelectedValueWithKey();
            public string AccountNumbers { get; set; }

            public string GeoNumbers { get; set; }
        }
    }
}