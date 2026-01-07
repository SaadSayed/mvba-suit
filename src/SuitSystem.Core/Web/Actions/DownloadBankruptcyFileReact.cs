using System;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DownloadBankruptcyFileReact : RequestHandler<DownloadBankruptcyFileReact.Request, RouteInfo>
    {
        private static readonly ILog aeridyAndDevLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadBankruptcyFileReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RouteInfo Download(string bankruptcyCaseId, string urlSafeKey)
        {
            var bankruptcyCase = _mediator.GetBankruptcyCase(bankruptcyCaseId); // checked
            var files = _mediator.Send(new ListBankruptcyFiles.Request(bankruptcyCase)).Result;
            var fileNameParts = ConvertToFileReactModel.ConvertUrlSafeFileKeyToFileNameParts(urlSafeKey);
            if (fileNameParts.Item1 != bankruptcyCaseId)
            {
                return new RouteInfo
                {
                    Alert = Alert.Failure("Provided file key does not belong to Bankruptcy Case " + bankruptcyCase.CaseNumber + ".")
                };
            }
            var match = files.FirstOrDefault(x => x.fileHash == fileNameParts.Item2);
            if (match is null)
            {
                return new RouteInfo
                {
                    Alert = Alert.Failure("The requested file is not in the list of files for Bankruptcy Case " + bankruptcyCase.CaseNumber + ".")
                };
            }
            string fileNameWithoutExtension = null;

            try
            {
                var filePath = match.path;

                fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
                var fileDownloadInfo = new FileDownloadInfo(filePath, match.fileType, match.name);

                return new RouteInfo
                {
                    File = new QueuedFileResultData(fileDownloadInfo)
                };
            }
            catch (Exception exception)
            {
                aeridyAndDevLogger.Error("Cannot find the " + (fileNameWithoutExtension ?? "") + " file", exception);
                return new RouteInfo
                {
                    Alert = Alert.Failure("Cannot find the " + (fileNameWithoutExtension ?? "") + " file, please try again.")
                };
            }
        }

        protected override RouteInfo Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new RouteInfo
                {
                    Alert = alert
                };
            }
            return Download(request.BankruptcyCaseId, request.Key);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string BankruptcyCaseId { get; set; } = "";
            [TsNotNull, ValidationRequireNonEmpty, NotNull]
            public string Key { get; set; } = "";
        }
    }
}