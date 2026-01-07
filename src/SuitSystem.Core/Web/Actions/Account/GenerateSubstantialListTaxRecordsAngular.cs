using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateSubstantialListTaxRecordsAngular : RequestHandler<GenerateSubstantialListTaxRecordsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSubstantialListTaxRecordsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(SubstantialListRequestModel requestModel)
        {
            var (queryModel, queryModelAlert) = _mediator.Send(new TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.Request(requestModel)).Result;
            if (queryModel is null)
            {
                return queryModelAlert;
            }
            var enterprisePropertyAccounts = _mediator.Send(new GetSubstantialListPropertyAccounts.Request(queryModel)).Result;
            var result = _mediator.Send(new WriteDataloadTaxRecordCsv.Request(enterprisePropertyAccounts, requestModel.Jurisdiction.SelectedValue?.Key)).Result;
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