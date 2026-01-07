using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateSubstantialListDDLAngular : RequestHandler<GenerateSubstantialListDDLAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSubstantialListDDLAngular(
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
            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(queryModel)).Result;
            var enterprisePropertyAccounts = _mediator.Send(new GetSubstantialListPropertyAccounts.Request(queryModel)).Result;
            var result = _mediator.Send(new GenerateDDL.Request(enterprisePropertyAccounts, calculationDate, requestModel.Jurisdiction.SelectedValue?.Value)).Result;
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