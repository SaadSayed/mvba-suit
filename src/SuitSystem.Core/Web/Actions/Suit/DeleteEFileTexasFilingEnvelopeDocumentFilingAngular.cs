using System.IO;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteEFileTexasFilingEnvelopeDocumentFilingAngular : RequestHandler<DeleteEFileTexasFilingEnvelopeDocumentFilingAngular.Request, Alert>
    {
        private const string BaseDirectoryKey = "SuitSystem.UploadTexFilingsDirectory";
        private readonly IEFileTexasFileSystemService _eFileTexasFileSystemService;
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteEFileTexasFilingEnvelopeDocumentFilingAngular(
            IMediator mediator,
            ISaveService saveService,
            IEFileTexasFileSystemService eFileTexasFileSystemService,
            IFileSystemService fileSystemService)
        {
            _mediator = mediator;
            _saveService = saveService;
            _eFileTexasFileSystemService = eFileTexasFileSystemService;
            _fileSystemService = fileSystemService;
        }

        private Alert Delete(ModelWithIntId model)
        {
            var eFileTexasDocumentFiling = _mediator.TryGetEFileTexasDocumentFiling(model.Id);
            if (eFileTexasDocumentFiling is null)
            {
                return Alert.Success("Deleted."); // apparently
            }
            var envelope = eFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope;

            if (envelope.EFileTexasDocumentFilings.Count == 1)
            {
                var deleteRequest = new DeleteEFileTexasCaseFilingEnvelopeByIdAngular.Request{
                    Id =envelope.Id.ToString()
                };
                return _mediator.Send(deleteRequest).Result;
            }

            var @case = eFileTexasDocumentFiling.EFileTexasCaseFilingEnvelope.Case;

            var filingDirectory = _eFileTexasFileSystemService.GetFilingDirectory(eFileTexasDocumentFiling, @case, BaseDirectoryKey);
            try
            {
                _fileSystemService.DeleteDirectoryRecursive(filingDirectory);
            }
            catch (IOException ioException)
            {
                if (ioException.Message.Contains("being used"))
                {
                    return Alert.Failure(ioException.Message, 500);
                }
            }

            var notification = _saveService.Delete<EFileTexasDocumentFiling>(model.Id);
            if (notification.IsSuccess())
            {
                envelope.EFileTexasDocumentFilings.Remove(eFileTexasDocumentFiling);
                _mediator.SaveToSqlServer(envelope);
            }

            return notification.BuildAlert<EFileTexasDocumentFiling>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            return Delete(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(ModelWithIntId model)
            {
                Model = model;
            }

            public ModelWithIntId Model { get; }
        }
    }
}