using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateDelinquentTaxStatementForMultipleAccounts : RequestHandler<GenerateDelinquentTaxStatementForMultipleAccounts.Request, Alert>
    {
        internal const string SessionKey = nameof(GenerateDelinquentTaxStatementForMultipleAccounts);
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateDelinquentTaxStatementForMultipleAccounts(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert GenerateTemplate(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, CalculationDate calculationDate, string filename = null)
        {
            return Generate(enterprisePropertyAccounts, calculationDate, filename ?? "accounts");
        }

        private Alert GenerateTemplate(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, string filename = null)
        {
            var currentTaxCalculationDate = _mediator.CurrentTaxCalculationDate();
            return Generate(enterprisePropertyAccounts, currentTaxCalculationDate, filename ?? "accounts");
        }

        private Alert Generate(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, CalculationDate calculationDate, [NotNull] string fileName)
        {
            var requestedByUser = _mediator.CurrentUser();

            var delinquentTaxStatementTemplateData = _mediator.Send(new ConvertToDelinquentTaxStatementTemplateData.Request(enterprisePropertyAccounts,
                new DelinquentTaxStatementFormData
                {
                    RequestedByUser = requestedByUser,
                    CalculationDate = calculationDate
                })).Result;

            var outputFileName = _mediator.Send(new GetValidFilePath.Request($"{fileName}.DelinquentTaxStatement", "docx")).Result;

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(delinquentTaxStatementTemplateData, "Enterprise_DelinquentTaxStmt", "Delinquent Tax Statement", outputFileName, requestedByUser, true)).Result;
            if (!notification.IsValid)
            {
                return notification.ToAlert();
            }

            var fileDownloadInfo = new FileDownloadInfo(outputFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(outputFileName));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(SessionKey, fileDownloadInfo, "Delinquent Tax Statement")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (request.CalculationDate is null)
            {
                return GenerateTemplate(request.EnterprisePropertyAccounts, request.Filename);
            }

            return GenerateTemplate(request.EnterprisePropertyAccounts, request.CalculationDate, request.Filename);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, CalculationDate calculationDate, string filename = null)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
                CalculationDate = calculationDate;
                Filename = filename;
            }

            public Request(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, string filename = null)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
                Filename = filename;
            }

            public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
            public CalculationDate CalculationDate { get; }
            public string Filename { get; }
        }
    }
}