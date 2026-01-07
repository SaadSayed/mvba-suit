using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateBatchWorksheetsAngular : RequestHandler<GenerateBatchWorksheetsAngular.Request, Alert>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string SelectAtLeastOnePropertyAccount = "Select at least one PropertyAccount!";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateBatchWorksheetsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate([CanBeNull] RavenBatch batch, IList<string> requestEnterprisePropertyAccountIds, int? taxCalculationMonth, int? taxCalculationYear)
        {
            var batchId = batch is null ? "" : batch.Id;
            var enterprisePropertyAccounts = _mediator.GetEnterprisePropertyAccountsInOrder(requestEnterprisePropertyAccountIds).ToList();
            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(taxCalculationMonth, taxCalculationYear, null)).Result;

            var result = _mediator.Send(new GenerateWorksheetDocument.Request(enterprisePropertyAccounts, calculationDate, batchId)).Result;
            return result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.BatchId)).Result;
            if (request.EnterprisePropertyAccountIds is null || !request.EnterprisePropertyAccountIds.Any())
            {
                return Alert.Failure(SelectAtLeastOnePropertyAccount);
            }
            int? taxCalculationYear = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationYear))
            {
                taxCalculationYear = request.TaxCalculationYear.GetYear();
            }

            int? taxCalculationMonth = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationMonthId))
            {
                taxCalculationMonth = request.TaxCalculationMonthId.GetMonth();
            }
            return Generate(batch, request.EnterprisePropertyAccountIds, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNull, CanBeNull]
            public string BatchId { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; } = new List<string>();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonthId { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
        }
    }
}