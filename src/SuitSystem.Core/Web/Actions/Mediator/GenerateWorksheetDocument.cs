using System;
using System.Collections.Generic;
using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GenerateWorksheetDocument : RequestHandler<GenerateWorksheetDocument.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateWorksheetDocument(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Generate(IList<EnterprisePropertyAccount> enterprisePropertyAccounts, CalculationDate calculationDate, string fileName)
        {
            if (calculationDate is null)
            {
                calculationDate = _mediator.CurrentTaxCalculationDate();
            }

            if (fileName.EmptyToNull() is null)
            {
                fileName = "accounts";
            }

            var requestedByUser = _mediator.CurrentUser();
            var currentDateTime = _mediator.CurrentDateTime();

            var worksheetTemplateData = _mediator.Send(new ConvertToWorksheetTemplateData.Request(enterprisePropertyAccounts,
                new WorksheetFormData
                {
                    RequestedByUser = requestedByUser,
                    CalculationDate = calculationDate
                })).Result;

            var outputFileName = _mediator.Send(new GetValidFilePath.Request($"{fileName}.Worksheet", "docx")).Result;

            var notification = _mediator.Send(new QueueTemplateGeneration.Request(worksheetTemplateData, "Enterprise_Worksheet", "Worksheet", outputFileName, requestedByUser, true)).Result;
            if (!notification.IsValid)
            {
                return notification.ToAlert();
            }

            try
            {
                var loginName = _mediator.CurrentUser().LoginName;
                var dateTimeUtc = currentDateTime.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                enterprisePropertyAccounts.ForEach(x =>
                {
                    x.History.Add(new PropertyAccountHistory
                    {
                        CreateDate = dateTimeUtc,
                        EventDate = dateTimeUtc,
                        Description = "Worksheet downloaded",
                        User = loginName,
                        TypeCode = PropertyAccountHistoryType.GeneralHistory.Description
                    });
                    _ravenDbSaveService.Save(x);
                });
            }
            catch (Exception exception)
            {
                return Alert.Failure(exception.Message, 500);
            }

            var fileDownloadInfo = new FileDownloadInfo(outputFileName, ReportOutputType.Docx.MimeType, Path.GetFileName(outputFileName));
            return _mediator.Send(new AddFileDownloadInfoToSession.Request(DownloadWorksheetAngular.SessionKey, fileDownloadInfo, "Worksheet Report")).Result;
        }

        protected override Alert Handle(Request request)
        {
            return Generate(request.EnterprisePropertyAccounts, request.CalculationDate, request.BatchName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IList<EnterprisePropertyAccount> enterprisePropertyAccounts, CalculationDate calculationDate = null, string batchName = null)
            {
                EnterprisePropertyAccounts = enterprisePropertyAccounts;
                CalculationDate = calculationDate;
                BatchName = batchName;
            }

            public Request(EnterprisePropertyAccount enterprisePropertyAccount, CalculationDate calculationDate)
                : this(new[] { enterprisePropertyAccount }, calculationDate, enterprisePropertyAccount.AccountNumber)
            {
            }

            public IList<EnterprisePropertyAccount> EnterprisePropertyAccounts { get; }
            public CalculationDate CalculationDate { get; }
            public string BatchName { get; }
        }
    }
}