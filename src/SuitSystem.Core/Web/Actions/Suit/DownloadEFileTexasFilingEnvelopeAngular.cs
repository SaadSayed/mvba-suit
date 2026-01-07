using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DownloadEFileTexasFilingEnvelopeAngular : RequestHandler<DownloadEFileTexasFilingEnvelopeAngular.Request, RouteInfo>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private const string BaseDirectoryKey = "SuitSystem.UploadTexFilingsDirectory";
        public static readonly string FileDownloadKey = "fileDownloadKey";
        private readonly IEFileTexasFileSystemService _eFileTexasFileSystemService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DownloadEFileTexasFilingEnvelopeAngular(
            IMediator mediator,
            IEFileTexasFileSystemService eFileTexasFileSystemService)
        {
            _mediator = mediator;
            _eFileTexasFileSystemService = eFileTexasFileSystemService;
        }

        private RouteInfo Download()
        {
            var model = _mediator.TryGetEntryFromSession<ModelWithIntId>(FileDownloadKey);
            _mediator.Send(new RemoveEntryFromSession.Request(FileDownloadKey));
            if (model is null || model.Id == 0)
            {
                return new RouteInfo
                {
                    Alert = Alert.Failure(FileNotExistsErrorMessage)
                };
            }

            var eFileTexasDocument = _mediator.TryGetEFileTexasDocument(model.Id);
            if (eFileTexasDocument is null)
            {
                throw new Exception("Cannot find the file, please try again.");
            }

            var @case = eFileTexasDocument.EFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.Case;

            var filePath = _eFileTexasFileSystemService.GetFullFilePath(eFileTexasDocument, @case, BaseDirectoryKey);
            var fileDownloadInfo = new FileDownloadInfo(filePath, eFileTexasDocument.EFileTexasDocumentType.Key, eFileTexasDocument.FileName);

            return new RouteInfo
            {
                File = new QueuedFileResultData(fileDownloadInfo)
            };
        }

        protected override RouteInfo Handle(Request request)
        {
            return Download();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RouteInfo>
        {
        }
    }
}