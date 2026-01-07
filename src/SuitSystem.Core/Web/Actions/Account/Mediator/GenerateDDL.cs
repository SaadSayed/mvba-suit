using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateDDL : RequestHandler<GenerateDDL.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateDDL(
            IMediator mediator)
        {
            _mediator = mediator;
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

            var outputFileName = _mediator.Send(new GetValidFilePath.Request($"{fileName}.DDL", "docx")).Result;

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(delinquentTaxStatementTemplateData, "SuitSystem_DDL", "DDL", outputFileName, requestedByUser, true)).Result;
            if (!notification.IsValid)
            {
                return notification.ToAlert();
            }

            var fileDownloadInfo = new FileDownloadInfo(outputFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(outputFileName));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadDelinquentTaxStatementRouteInfoAngular.SessionKey, fileDownloadInfo, "DDL")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.EnterprisePropertyAccounts, request.CalculationDate, request.FileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IEnumerable<EnterprisePropertyAccount> enterprisePropertyAccounts, CalculationDate calculationDate, string fileName = null)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
                CalculationDate = calculationDate;
                FileName = fileName;
            }

            public IEnumerable<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
            public CalculationDate CalculationDate { get; }
            public string FileName { get; }
        }
    }
}