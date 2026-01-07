using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DeleteBatchAccountsAngular : RequestHandler<DeleteBatchAccountsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBatchAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(RavenBatch batch, IList<string> requestEnterprisePropertyAccountIds)
        {

            _mediator.Send(new DeleteBatchPropertyAccounts.Request(batch, requestEnterprisePropertyAccountIds)).Wait();

            return Alert.Success("Successfully deleted the selected account(s).");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            if (request.EnterprisePropertyAccountIds.Count == 0)
            {
                return Alert.Failure("Select at least one PropertyAccount!");
            }

            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.BatchKey)).Result;
            if (batch is null)
            {
                return Alert.Failure("Batch doesn't exist in the system");
            }
            return Delete(batch, request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string BatchKey { get; set; } = "";
        }
    }
}