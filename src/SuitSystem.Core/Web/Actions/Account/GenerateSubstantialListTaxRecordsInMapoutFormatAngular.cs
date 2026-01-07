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

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateSubstantialListTaxRecordsInMapoutFormatAngular : RequestHandler<GenerateSubstantialListTaxRecordsInMapoutFormatAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSubstantialListTaxRecordsInMapoutFormatAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(SubstantialListRequestModel requestModel)
        {
            IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts;
            if (requestModel.EnterprisePropertyAccountIds is null || requestModel.EnterprisePropertyAccountIds.Count == 0)
            {
                var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(requestModel)).Result;
                if (queryModel is null)
                {
                    return queryModelAlert;
                }

                enterprisePropertyAccounts = _mediator.Send(new GetSubstantialListPropertyAccounts.Request(queryModel)).Result;
            }
            else
            {
                enterprisePropertyAccounts = _mediator.GetEnterprisePropertyAccountsInOrder(requestModel.EnterprisePropertyAccountIds).ToList();
                if (!enterprisePropertyAccounts.Any())
                {
                    return Alert.Failure("No accounts to download.");
                }
                if (requestModel.Jurisdiction is null)
                {
                    requestModel.Jurisdiction = new DropDownListModel();
                }

                if (requestModel.Jurisdiction.SelectedValue is null)
                {
                    requestModel.Jurisdiction.SelectedValue = new KeyValue(enterprisePropertyAccounts.First().JurisdictionKey, ""); // pick one
                }
            }

            var result = _mediator.Send(new WriteTaxRecordsInMapoutFormatCsv.Request(enterprisePropertyAccounts, requestModel.Jurisdiction.SelectedValue?.Key)).Result;
            return result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.Model);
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