using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateSubstantialListDelinquentTaxStatementsAngular : RequestHandler<GenerateSubstantialListDelinquentTaxStatementsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSubstantialListDelinquentTaxStatementsAngular(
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
            var result = _mediator.Send(new GenerateDelinquentTaxStatementForMultipleAccounts.Request(enterprisePropertyAccounts, requestModel.Jurisdiction.SelectedValue?.Value)).Result;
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