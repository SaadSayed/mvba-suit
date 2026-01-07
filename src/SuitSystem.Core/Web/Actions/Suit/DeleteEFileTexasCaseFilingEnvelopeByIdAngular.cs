using System.IO;

using JetBrains.Annotations;

using log4net;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.eFileTexas;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteEFileTexasCaseFilingEnvelopeByIdAngular : RequestHandler<DeleteEFileTexasCaseFilingEnvelopeByIdAngular.Request, Alert>
    {
        private const string BaseDirectoryKey = "SuitSystem.UploadTexFilingsDirectory";
        private static readonly ILog developerLogger = LogManager.GetLogger(ChatDeveloperAppender.ConfigLabel);
        private readonly IEFileTexasFileSystemService _eFileTexasFileSystemService;
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteEFileTexasCaseFilingEnvelopeByIdAngular(
            ISaveService saveService,
            IMediator mediator,
            IEFileTexasFileSystemService eFileTexasFileSystemService,
            IFileSystemService fileSystemService)
        {
            _saveService = saveService;
            _mediator = mediator;
            _eFileTexasFileSystemService = eFileTexasFileSystemService;
            _fileSystemService = fileSystemService;
        }

        private Alert Delete(string envelopeId)
        {
            var envelope = _mediator.GetEFileTexasCaseFilingEnvelope(envelopeId); // checked
            if (envelope.Status != EFileTexasEnvelopeStatus.Draft && !_mediator.CurrentUserPermissions().IsAdmin)
            {
                if (envelope.Status == EFileTexasEnvelopeStatus.Queued)
                {
                    return Alert.Failure("This envelope is being processed for submission to the court and can no longer be deleted.");
                }

                return Alert.Failure("This envelope has been submitted to the court and can no longer be deleted.");
            }

            var @case = envelope.Case;

            var filingEnvelopeDirectory = _eFileTexasFileSystemService.GetFilingEnvelopeDirectory(envelope, BaseDirectoryKey);
            try
            {
                _fileSystemService.DeleteDirectoryRecursive(filingEnvelopeDirectory);
            }
            catch (IOException exception)
            {
                developerLogger.Error("Caught Exception in " + GetType().Name, exception);

                // directory is not empty
            }

            var notification = _saveService.Delete<EFileTexasCaseFilingEnvelope>(envelope.Id);
            if (notification.IsSuccess())
            {
                @case.EFileTexasCaseFilingEnvelopes.Remove(envelope);
                _mediator.SaveToSqlServer(@case);
            }

            return notification.BuildAlert<EFileTexasCaseFilingEnvelope>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Delete(request.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasCaseFilingEnvelope))]
            public string Id { get; set; } = "";
        }
    }
}