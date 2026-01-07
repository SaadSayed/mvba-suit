using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Domain
{
    public class RavenSuitEFileTexasCaseFilingEnvelope : IRavenChildObject
    {
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime CreateDate { get; set; }
        public int CreatedById { get; set; }
        public string CreatedByName { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? DateCancelled { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? DateQueued { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? DateSent { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string DocketId { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public DateTime? DocumentFiledDate { get; set; }
        public int EFileTexasCaseFilingEnvelopeId { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string EnvelopeName { get; set; }
        public string ErrorMessage { get; set; }
        public string FilingEnvelopeId { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string FilingGuid { get; set; }
        public DateTime LastUpdatedAt { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string LastUpdatedByKey { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string LastUpdatedByName { get; set; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		public int SubmitterId { get; set; }
        public string SubmitterName { get; set; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string Status { get; set; }
        public DateTime StatusDate { get; set; }

        public IList<RavenSuitFiling> Filings { get; set; } = new List<RavenSuitFiling>();
        [CanBeNull]
        public string EFilingApiKey { get; set; }
        [NotNull]
        public string ServiceType { get; set; } = "";

        public int GetDbId()
        {
            return EFileTexasCaseFilingEnvelopeId;
        }
    }

    public class RavenSuitFiling
    {
        public int Id { get; set; }
        public string Details { get; set; }
	    public string ErrorMessage { get; set; }
	    public string Reason { get; set; }
	    public string ReviewComments { get; set; }
	    public int DocumentId { get; set; }
	    // ReSharper disable once UnusedAutoPropertyAccessor.Global
		public string FilingSubmissionComment { get; set; }
	    public EFileTexasFilingStatus Status { get; set; }
        public DateTime? DateCompleted { get; set; }

        public IList<RavenSuitFilingDocument> Documents { get; set; } = new List<RavenSuitFilingDocument>();
        public IList<RavenSuitFilingAttachment> Attachments { get; set; } = new List<RavenSuitFilingAttachment>();
        public string FilingGuid { get; set; }

        [CanBeNull]
        public RavenSuitFilingDocument GetLeadDocument()
        {
            return Documents.FirstOrDefault(x => x.EFileTexasDocumentType == EFileTexasDocumentType.LeadDocument);
        }

        public  DateTime GetStatusDate(RavenSuitEFileTexasCaseFilingEnvelope envelope)
        {
            {
                if (!(DateCompleted is null))
                {
                    return DateCompleted.Value;
                }
                if (!(envelope.DateCancelled is null))
                {
                    return envelope.DateCancelled.Value;
                }
                if (!(envelope.DateSent is null))
                {
                    return envelope.DateSent.Value;
                }
                if (!(envelope.DateQueued is null))
                {
                    return envelope.DateQueued.Value;
                }
                return envelope.CreateDate;
            }
        }
    }

    public class RavenSuitFilingAttachment
    {
        public EFileTexasDocumentType EFileTexasDocumentType { get; set; }
        public string FileName { get; set; }
        public string DocumentTypeCode { get; set; }
        public int DisplayOrderNumber { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Stamped { get; set; }
        public string FilingComponentCode { get; set; }
        public string Description { get; set; }
        public string CreatedByKey { get; set; }
        public int LegalDocumentId { get; set; }
        public string LegalDocumentName { get; set; }
        public IList<RavenSuitFilingDocumentOptionalService> OptionalServices { get; set; } = new List<RavenSuitFilingDocumentOptionalService>();
        public int Id { get; set; }
    }

    public class RavenSuitFilingDocument
    {
        public EFileTexasDocumentType EFileTexasDocumentType { get; set; }
        public string FileName { get; set; }
        public string DocumentTypeCode { get; set; }
        public int DisplayOrderNumber { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Stamped { get; set; }
        public string FilingComponentCode { get; set; }
        public string Description { get; set; }
        public string CreatedByKey { get; set; }
        public int LegalDocumentId { get; set; }
        public string LegalDocumentName { get; set; }
        public IList<RavenSuitFilingDocumentOptionalService> OptionalServices { get; set; } = new List<RavenSuitFilingDocumentOptionalService>();
        public int Id { get; set; }
    }

    public class RavenSuitFilingDocumentOptionalService
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public int? Multiplier { get; set; }
    }
}