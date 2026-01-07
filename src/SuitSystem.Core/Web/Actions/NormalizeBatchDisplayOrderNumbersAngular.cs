using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class NormalizeBatchDisplayOrderNumbersAngular : RequestHandler<NormalizeBatchDisplayOrderNumbersAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeBatchDisplayOrderNumbersAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Normalize(RavenBatch batch, IList<string> requestEnterprisePropertyAccountsSortOrder)
        {
            var idLookup = batch.PropertyAccounts
                    .GroupBy(x => x.EnterprisePropertyAccountId)
                    .ToDictionary(x => x.Key, x => x.First());

            // potential exception here if we receive account ids that do not belong to this batch
            var invalidIds = requestEnterprisePropertyAccountsSortOrder.Where(x => !idLookup.ContainsKey(x)).ToList();
            if (invalidIds.Any())
            {
                return Alert.Failure("Please only provide ids for accounts that belong to this batch.");
            }

            // if they only provide some of the ids then not all display order numbers will be as expected
            // that's on the user

            var displayOrderNumber = 1;
            requestEnterprisePropertyAccountsSortOrder
                    .Select(x =>
                    {
                        idLookup[x].DisplayOrderNumber = displayOrderNumber++;
                        return idLookup[x];
                    })
                    .ToList()
                    .NormalizeDisplayOrderNumbers(); // display order numbers are changed here

            var result = _mediator.Send(new SaveBatchInRavenDb.Request(batch)).Result;
            if (!result.IsSuccess())
            {
                return Alert.Failure(result.Text);
            }

            return Alert.Success("Property accounts were successfully re-ordered.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.Id)).Result;
            if (batch is null)
            {
                return Alert.Failure("Cannot find the batch, was it deleted?");
            }

            if (batch.PropertyAccounts is null || !batch.PropertyAccounts.Any())
            {
                return Alert.Failure("This batch has no accounts to order.");
            }

            if (request.SortOrder.Count == 0)
            {
                return Alert.Failure("Please provide property account ids in desired order.");
            }
            return Normalize(batch, request.SortOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}