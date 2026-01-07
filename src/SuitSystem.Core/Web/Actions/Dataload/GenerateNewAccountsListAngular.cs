using System.Diagnostics;
using System.IO;
using System.Linq;

using EtlGate;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GenerateNewAccountsListAngular : RequestHandler<GenerateNewAccountsListAngular.Request, Alert>
    {
        public const string NewAccountList = "newAccountsPath";
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GenerateNewAccountsListAngular(IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(string requestFileName)
        {
            var data = _mediator.Send(new GetDataloadFileNewAccountsAngular.Request(requestFileName)).Result;
            var records = data.Added.Select(x => new Record(new[] { x.Owner.Name, x.Owner.Address?.CareOf, x.Owner.Address?.Street, x.Owner.Address?.City, x.Owner.Address?.State, x.Owner.Address?.ZipCode, x.Owner.Address?.ZipPlus, x.AccountNumber, x.BaseTaxDecimal.ToString(), x.TaxYear },
                    "Name",
                    "CareOf",
                    "Street",
                    "City",
                    "State",
                    "ZipCode",
                    "ZipPlus",
                    "AccountNumber",
                    "BaseTax",
                    "TaxYear"))
                .ToList();

            var outputFilePath = _mediator.Send(new WriteRecordsToCsvFileInTempDir.Request(records, requestFileName + ".new_accounts.csv")).Result;
            var downloadInfo = new FileDownloadInfo(outputFilePath, ReportOutputType.Csv.MimeType, requestFileName + ".new_accounts.csv");
            var result = _mediator.Send(new AddFileDownloadInfoToSession.Request(NewAccountList, downloadInfo, "new dataload accounts")).Result;
            return result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, request.FileName);
            if (!_mediator.FileExists(filePath))
            {
                return Alert.Failure("File '" + request.FileName + "' not found.");
            }
            return Generate(request.FileName);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string FileName { get; set; } = "";
        }
    }
}