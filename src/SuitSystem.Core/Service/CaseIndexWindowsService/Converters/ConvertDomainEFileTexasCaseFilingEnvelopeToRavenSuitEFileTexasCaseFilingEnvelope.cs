using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainEFileTexasCaseFilingEnvelopeToRavenSuitEFileTexasCaseFilingEnvelope : RequestHandler<ConvertDomainEFileTexasCaseFilingEnvelopeToRavenSuitEFileTexasCaseFilingEnvelope.Request, RavenSuitEFileTexasCaseFilingEnvelope>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainEFileTexasCaseFilingEnvelopeToRavenSuitEFileTexasCaseFilingEnvelope(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenSuitEFileTexasCaseFilingEnvelope Convert(EFileTexasCaseFilingEnvelope source)
        {
            var submitter = _mediator.Send(new ResolveUserAlias.Request(source.Submitter)).Result;
            var lastUpdatedBy = _mediator.Send(new ResolveUserAlias.Request(source.LastUpdatedBy)).Result;
            // ReSharper disable UseObjectOrCollectionInitializer
            var result = new RavenSuitEFileTexasCaseFilingEnvelope();
            result.EFileTexasCaseFilingEnvelopeId = source.Id;
            result.FilingEnvelopeId = source.FilingEnvelopeId;
            result.ErrorMessage = source.ErrorMessage;
            result.SubmitterId = submitter?.Id ?? 0;
            result.SubmitterName = submitter?.DisplayName ?? "Unknown";
            result.CreatedById = source.CreatedBy.Id;
            result.CreatedByName = source.CreatedBy.DisplayName;
            result.Status = source.Status.Key;
            result.CreateDate = source.CreateDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.DateCancelled = source.DateCancelled.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.DateQueued = source.DateQueued.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.DateSent = source.DateSent.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.DocketId = source.DocketId;
            result.DocumentFiledDate = source.DocumentFiledDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.EFilingApiKey = source.EFilingApi?.Key;
            result.EnvelopeName = source.EnvelopeName;
            result.FilingGuid = source.FilingGuid;
            result.LastUpdatedAt = source.LastUpdatedAt.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.LastUpdatedByKey = lastUpdatedBy.Key;
            result.LastUpdatedByName = lastUpdatedBy.DisplayName;
            result.Filings = source.EFileTexasDocumentFilings
                .Select(x => ConvertToRavenSuitFiling(source.ErrorMessage, x))
                .OrderBy(x => x.Id)
                .ToArray();
            result.StatusDate = source.StatusDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
            result.ServiceType = source.ServiceType.Key;
            // ReSharper restore UseObjectOrCollectionInitializer

            return result;
        }

        private static RavenSuitFiling ConvertToRavenSuitFiling(string envelopeErrorMessage, EFileTexasDocumentFiling filing)
        {
            var leadDocument = filing.LeadDocument;
            var ravenSuitFiling = new RavenSuitFiling
            {
                Id = filing.Id,
                Details = leadDocument.FileName,
                DocumentId = leadDocument.Id,
                Status = !string.IsNullOrEmpty(envelopeErrorMessage) ? EFileTexasFilingStatus.Error : filing.Status,
                DateCompleted = filing.DateCompleted.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                ErrorMessage = filing.ErrorMessage,
                Reason = filing.Reason,
                ReviewComments = filing.ReviewComments,
                FilingSubmissionComment = filing.FilingSubmissionComment,
                Documents = filing.EFileTexasDocuments.Select(ConvertToRavenSuitFilingDocument).ToList(),
                Attachments = filing.Attachments.Select(ConvertToRavenSuitFilingAttachment).ToList(),
                FilingGuid = filing.FilingGuid
            };

            return ravenSuitFiling;
        }

        private static RavenSuitFilingAttachment ConvertToRavenSuitFilingAttachment(EFileTexasDocument document)
        {
            return new RavenSuitFilingAttachment
            {
                Id = document.Id,
                FileName = document.FileName,
                DocumentTypeCode = document.DocumentTypeCode,
                DisplayOrderNumber = document.DisplayOrderNumber,
                CreateDate = document.CreateDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Stamped = document.Stamped,
                FilingComponentCode = document.FilingComponentCode,
                Description = document.Description,
                CreatedByKey = document.CreatedBy.Key,
                LegalDocumentId = document.LegalDocument.Id,
                LegalDocumentName = document.LegalDocument.Name, // denormalize
                EFileTexasDocumentType = document.EFileTexasDocumentType,
                OptionalServices = document.OptionalServices.Select(ConvertToRavenSuitFilingDocumentOptionalService).ToList()
            };
        }

        private static RavenSuitFilingDocument ConvertToRavenSuitFilingDocument(EFileTexasDocument document)
        {
            return new RavenSuitFilingDocument
            {
                Id = document.Id,
                FileName = document.FileName,
                DocumentTypeCode = document.DocumentTypeCode,
                DisplayOrderNumber = document.DisplayOrderNumber,
                CreateDate = document.CreateDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                Stamped = document.Stamped,
                FilingComponentCode = document.FilingComponentCode,
                Description = document.Description,
                CreatedByKey = document.CreatedBy.Key,
                LegalDocumentId = document.LegalDocument.Id,
                LegalDocumentName = document.LegalDocument.Name, // denormalize
                EFileTexasDocumentType = document.EFileTexasDocumentType,
                OptionalServices = document.OptionalServices.Select(ConvertToRavenSuitFilingDocumentOptionalService).ToList()
            };
        }

        private static RavenSuitFilingDocumentOptionalService ConvertToRavenSuitFilingDocumentOptionalService(EFileTexasLeadDocumentOptionalService optionalService)
        {
            return new RavenSuitFilingDocumentOptionalService
            {
                Code = optionalService.Code,
                Description = optionalService.Description,
                Multiplier = optionalService.Multiplier
            };
        }

        protected override RavenSuitEFileTexasCaseFilingEnvelope Handle(Request request)
        {
            return Convert(request.Envelope);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitEFileTexasCaseFilingEnvelope>
        {
            public Request(EFileTexasCaseFilingEnvelope envelope)
            {
                Envelope = envelope;
            }

            public EFileTexasCaseFilingEnvelope Envelope { get; }
        }
    }
}