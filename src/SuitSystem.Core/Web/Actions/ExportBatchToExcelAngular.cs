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
    public sealed class ExportBatchToExcelAngular : RequestHandler<ExportBatchToExcelAngular.Request, Alert>
    {
        public const string SessionKey = nameof(ExportBatchToExcelAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ExportBatchToExcelAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Export(RavenBatch batch, IList<string> requestEnterprisePropertyAccountIds, int? taxCalculationMonth, int? taxCalculationYear)
        {

            if (requestEnterprisePropertyAccountIds is null || requestEnterprisePropertyAccountIds.Count == 0)
            {
                requestEnterprisePropertyAccountIds = batch.EnterprisePropertyAccountIds.ToList();
            }

            var enterprisePropertyAccounts = _mediator.GetEnterprisePropertyAccountsInOrder(requestEnterprisePropertyAccountIds).ToList();
            var reportFileName = _mediator.Send(new ExportAccountsToCsv.Request(enterprisePropertyAccounts,
                new SubstantialListQueryModel
                {
                    TaxCalculationMonth = taxCalculationMonth,
                    TaxCalculationYear = taxCalculationYear
                })).Result;
            if (!reportFileName.Item2.IsValid)
            {
                return Alert.Failure("Error generating Account Export - " + reportFileName);
            }

            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, reportFileName.Item1, "Batch Account Export")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var batch = _mediator.Send(new TryGetBatchByKey.Request(request.BatchId)).Result;
            if (batch is null)
            {
                return Alert.Failure("Unable to load your batch. Was it deleted?");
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
            return Export(batch, request.EnterprisePropertyAccountIds, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string BatchId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public IList<string> EnterprisePropertyAccountIds { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonthId { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
        }
    }
}