using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteBatchPropertyAccounts : RequestHandler<DeleteBatchPropertyAccounts.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBatchPropertyAccounts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Delete(RavenBatch batch, IEnumerable<string> enterprisePropertyAccountIds)
        {
            foreach (var enterpriseId in enterprisePropertyAccountIds)
            {
                var batchEnterprisePropertyAccount = batch.PropertyAccounts.FirstOrDefault(x => x.EnterprisePropertyAccountId == enterpriseId);
                if (batchEnterprisePropertyAccount is null)
                {
                    continue;
                }

                batch.PropertyAccounts.Remove(batchEnterprisePropertyAccount);
            }

            var displayOrderNumber = 1;
            foreach (var propertyAccount in batch.PropertyAccounts)
            {
                propertyAccount.DisplayOrderNumber = displayOrderNumber++;
            }

            return _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Delete(request.Batch, request.EnterprisePropertyAccountsIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(RavenBatch batch, IList<string> enterprisePropertyAccountsIds)
            {
                Batch = batch;
                EnterprisePropertyAccountsIds = enterprisePropertyAccountsIds;
            }

            public RavenBatch Batch { get; }
            public IList<string> EnterprisePropertyAccountsIds { get; }
        }
    }
}