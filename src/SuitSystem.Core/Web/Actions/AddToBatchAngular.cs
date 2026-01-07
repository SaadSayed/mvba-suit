using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class AddToBatchAngular : RequestHandler<AddToBatchAngular.Request, BatchListModel>
    {
        public const string AccountWasAddedToYourBatchMessage = "Account was added to your Batch";
        public const string AccountsWereAddedToYourBatchMessage = "Accounts were added to your Batch";
        // ReSharper disable once MemberCanBePrivate.Global
        public const string SelectAtLeastOnePropertyAccount = "Select at least one PropertyAccount!";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddToBatchAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BatchListModel Add(RavenBatch batch, IList<string> requestEnterprisePropertyAccountIds)
        {

            var existing = batch.EnterprisePropertyAccountIds.Where(requestEnterprisePropertyAccountIds.Contains).ToList();
            if (existing.Count == requestEnterprisePropertyAccountIds.Count)
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure("The account" + (existing.Count == 1 ? "" : "s") + " you selected " + (existing.Count == 1 ? "is" : "are") + " already in the batch.")
                };
            }

            if (existing.Any())
            {
                requestEnterprisePropertyAccountIds = requestEnterprisePropertyAccountIds.Where(x => !existing.Contains(x)).ToList();
            }

            var propertyAccounts = _mediator.Send(new GetPropertyAccountsInOrder.Request(requestEnterprisePropertyAccountIds)).Result;
            if (propertyAccounts is null)
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure("Unable to fetch Tax Records")
                };
            }

            if (!batch.IsDefault)
            {
                batch.IsDefault = true;
            }

            var displayOrderNumber = batch.PropertyAccounts.Any() ? batch.PropertyAccounts.Max(x => x.DisplayOrderNumber) + 1 : 1;
            foreach (var propertyAccount in propertyAccounts)
            {
                var batchPropertyAccount = new RavenBatchPropertyAccount
                {
                    EnterprisePropertyAccountId = propertyAccount.EnterprisePropertyAccountId,
                    DisplayOrderNumber = displayOrderNumber++
                };
                batch.PropertyAccounts.Add(batchPropertyAccount);
            }

            _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Wait();
            _mediator.Send(new FixDefaultBatch.Request(batch));
            var message = requestEnterprisePropertyAccountIds.Count != 1 ? AccountsWereAddedToYourBatchMessage : AccountWasAddedToYourBatchMessage;
            var batchListModel = _mediator.Send(new ListBatchesForUserAngular.Request()).Result;
            batchListModel.Alert = Alert.Success($"{message}: {batch.Name}");
            return batchListModel;
        }

        protected override BatchListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BatchListModel
                {
                    Alert = alert
                };
            }
            if (request.EnterprisePropertyAccountIds.Count == 0)
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure(SelectAtLeastOnePropertyAccount)
                };
            }

            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.BatchKey)).Result;
            if (batch is null)
            {
                return new BatchListModel
                {
                    Alert = Alert.Failure("Selected batch was not found in the database. Refresh the screen and try again.")
                };
            }
            return Add(batch, request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BatchListModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string BatchKey { get; set; } = "";
        }
    }
}