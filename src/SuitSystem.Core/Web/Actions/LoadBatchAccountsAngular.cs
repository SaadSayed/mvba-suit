using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class LoadBatchAccountsAngular : RequestHandler<LoadBatchAccountsAngular.Request, BatchAccountsModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LoadBatchAccountsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BatchAccountsModel Load(RavenBatch batch, int pageNumber, int pageSize)
        {
            var userCache = _mediator.CreateUserCache();

            var propertyAccountIds = batch.PropertyAccounts.OrderBy(x => x.DisplayOrderNumber).Select(x => x.EnterprisePropertyAccountId).Skip(pageNumber * pageSize).Take(pageSize);
            var accountsModel = _mediator.Send(new ProcessBatchAccounts.Request(propertyAccountIds, userCache)).Result;
            var result = new BatchAccountsModel
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Id = batch.Id,
                List = accountsModel.PropertyAccounts,
                TotalCount = batch.PropertyAccounts.Count,
                ReturnResultsMessage = batch.PropertyAccounts.Count > 1 ? $"{batch.PropertyAccounts.Count} property accounts in your batch" : $"{batch.PropertyAccounts.Count} property account in your batch"
            };
            return result;
        }

        protected override BatchAccountsModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchAccountsModel
                {
                    Alert = alert
                };
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.Id)).Result;
            if (batch is null)
            {
                return new BatchAccountsModel
                {
                    Alert = Alert.Failure("Unable to load batch " + request.Id + ". Was it deleted?")
                };
            }
            return Load(batch, request.PageNumber, request.PageSize);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchAccountsModel>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [ValidationType(FieldValidationType.ZeroBasedIntegerRange)]
            public int PageNumber { get; set; }
            [ValidationType(FieldValidationType.OneBasedIntegerRange)]
            public int PageSize { get; set; } = GetMenuModel.PageSize;
        }
    }
}