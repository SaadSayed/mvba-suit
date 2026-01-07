using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ExportBatchToWordAngular : RequestHandler<ExportBatchToWordAngular.Request, Alert>
    {
        public const string SessionKey = nameof(ExportBatchToWordAngular);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ExportBatchToWordAngular(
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

            var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(taxCalculationMonth, taxCalculationYear, null)).Result;
            var user = _mediator.CurrentUser();
            var formData = Populate(user, calculationDate);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var userCache = _mediator.CreateUserCache();
            var enterprisePropertyAccounts = _mediator.GetEnterprisePropertyAccountsInOrder(requestEnterprisePropertyAccountIds).ToList();
            var substantialListAccounts = enterprisePropertyAccounts.Select(x => _mediator.Send(new ConvertToSubstantialListAccount.Request(x, calculationDate, null, subjurisdictionCache, userCache)).Result).ToList();
            var tempFileName = _mediator.Send(new GenerateSubstantialListPropertyAccountWordDocument.Request(substantialListAccounts, formData, user)).Result;
            var fileDownloadInfo = new FileDownloadInfo(tempFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(tempFileName.Replace("Substantial", "Batch")));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Batch Account List")).Result;
        }

        private static SubstantialListFormData Populate(User user, CalculationDate calculationDate)
        {
            var formData = new SubstantialListFormData
            {
                RequestedByUser = user.DisplayName,
                Jurisdiction = null,
                CalculationDate = calculationDate.DisplayString,
                ExcludeAccountsWith = null,
                IncludePropertyTypes = null,
                ExcludeAccounts = null,
                IncludeZeroDueAccounts = null,
                AmountRange = null,
                SortBy = null
            };

            return formData;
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