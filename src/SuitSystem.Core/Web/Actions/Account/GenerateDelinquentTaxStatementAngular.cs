using System;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class GenerateDelinquentTaxStatementAngular : RequestHandler<GenerateDelinquentTaxStatementAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateDelinquentTaxStatementAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(EnterprisePropertyAccount enterprisePropertyAccount, [CanBeNull] int? taxCalculationMonth, [CanBeNull] int? taxCalculationYear)
        {
            try
            {
                var currentDateTime = _mediator.CurrentDateTime();
                var calculationMonth = taxCalculationMonth ?? currentDateTime.Month;
                var calculationYear = taxCalculationYear ?? currentDateTime.Year;
                var calculationDate = new CalculationDate(calculationMonth, calculationYear);
                var tempFileName = GenerateTemplate(enterprisePropertyAccount, calculationDate, _mediator.CurrentUser());
                var fileDownloadInfo = new FileDownloadInfo(tempFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(tempFileName));
                return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadDelinquentTaxStatementAngular.SessionKey, fileDownloadInfo, "Delinquent Tax Statement")).Result;
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }
        }

        private string GenerateTemplate(EnterprisePropertyAccount enterprisePropertyAccount, CalculationDate calculationDate, User requestedByUser)
        {
            var worksheetTemplateData = _mediator.Send(new ConvertToDelinquentTaxStatementTemplateData.Request(new[] { enterprisePropertyAccount },
                new DelinquentTaxStatementFormData
                {
                    RequestedByUser = requestedByUser,
                    CalculationDate = calculationDate
                })).Result;

            var outputFileName = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, enterprisePropertyAccount.AccountNumber.Replace(": ", ".") + "." + _mediator.CurrentDateTime().ToString("yyyyMMdd.HHmmss") + ".DelinquentTaxStatement.docx");

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(worksheetTemplateData, "Enterprise_DelinquentTaxStmt", "Delinquent Tax Statement", outputFileName, requestedByUser, true)).Result;
            if (!notification.IsValid)
            {
                throw new Exception(notification.ToString());
            }

            return outputFileName;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId);
            int? taxCalculationYear = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationYear))
            {
                taxCalculationYear = request.TaxCalculationYear.GetYear();  // checked by IsValidRequest
            }

            int? taxCalculationMonth = null;
            if (!string.IsNullOrEmpty(request.TaxCalculationMonth))
            {
                taxCalculationMonth = request.TaxCalculationMonth.GetMonth();  // checked by IsValidRequest
            }

            return Generate(enterprisePropertyAccount, taxCalculationMonth, taxCalculationYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Month), ValidationReplaceZeroValueWithNull]
            public string TaxCalculationMonth { get; set; }
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string TaxCalculationYear { get; set; }
        }
    }
}