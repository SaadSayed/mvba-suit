using System;
using System.Linq;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class SuitCaseEFileFilingDetailsMapReduceIndex : AbstractIndexCreationTask<RavenSuitCase, SuitCaseEFileFilingDetail>
	{
		public SuitCaseEFileFilingDetailsMapReduceIndex()
		{

			Map = suitCases =>
				from suitCase in suitCases
				from envelope in suitCase.EFileTexasCaseFilingEnvelopes
				from filing in envelope.Filings
				select new SuitCaseEFileFilingDetail
				       {
					       FilingId = filing.Id,
					       EnvelopeId = envelope.EFileTexasCaseFilingEnvelopeId,
					       EnvelopeNumber = envelope.FilingEnvelopeId,
						   FilingCountyId = suitCase.FilingCountyId,
						   FilingCourtId = suitCase.FilingCourtId,
						   SubmitterName = envelope.SubmitterName,
					       Status = filing.Status,
					       StatusDate = envelope.StatusDate,
                           LastUpdatedByName = envelope.LastUpdatedByName,
                           FilingDetails = filing.Details,
					       DocumentId = filing.DocumentId,
					       CreatedById = envelope.CreatedById,
					       LastUpdatedAt = envelope.LastUpdatedAt,
					       CaseId = suitCase.CaseId,
					       CreatedByName = envelope.CreatedByName,
					       Notes = ((filing.ErrorMessage ?? "") + " " + (envelope.ErrorMessage ?? "") + " " + (filing.Reason ?? "") + " " + (filing.ReviewComments ?? "")).Trim(),
					       PlaintiffStyling = suitCase.PlaintiffStyling,
					       DefendantStyling = suitCase.DefendantStyling,
						   CauseNumber = suitCase.CauseNumber,
						   ControlNumber = suitCase.ControlNumber,
						   DateCreated = envelope.CreateDate,
					       KeywordSearchText = null // make raven happy
				       };
			Reduce = results =>
				from grouped in results.GroupBy(x => x.FilingId)
				from filingDetail in grouped
				select new SuitCaseEFileFilingDetail
				       {
					       FilingId = filingDetail.FilingId,
					       EnvelopeId = filingDetail.EnvelopeId,
						   FilingCountyId = filingDetail.FilingCountyId,
						   FilingCourtId = filingDetail.FilingCourtId,
					       EnvelopeNumber = filingDetail.EnvelopeNumber,
					       SubmitterName = filingDetail.SubmitterName,
					       Status = filingDetail.Status,
					       StatusDate = filingDetail.StatusDate,
                           LastUpdatedByName = filingDetail.LastUpdatedByName,
                            DocumentId = filingDetail.DocumentId,
					       FilingDetails = filingDetail.FilingDetails,
					       CreatedById = filingDetail.CreatedById,
					       LastUpdatedAt = filingDetail.LastUpdatedAt,
					       CaseId = filingDetail.CaseId,
					       CreatedByName = filingDetail.CreatedByName,
					       Notes = filingDetail.Notes,
					       KeywordSearchText = filingDetail.CaseDetails + " " + filingDetail.EnvelopeNumber + " " + filingDetail.FilingDetails + " " + filingDetail.SubmitterName + " "
						       + filingDetail.Status + " " + " " + filingDetail.StatusDate.ToShortDateString() + " " + filingDetail.Notes,
					       PlaintiffStyling = filingDetail.PlaintiffStyling,
					       DefendantStyling = filingDetail.DefendantStyling,
					       CauseNumber = filingDetail.CauseNumber,
					       ControlNumber = filingDetail.ControlNumber,
					       DateCreated = filingDetail.DateCreated
				};

			Store(x => x.Id, FieldStorage.Yes);
			Store(x => x.FilingCountyId, FieldStorage.Yes);
			Store(x => x.FilingCourtId, FieldStorage.Yes);
			Store(x => x.EnvelopeNumber, FieldStorage.Yes);
			Store(x => x.FilingDetails, FieldStorage.Yes);
			Store(x => x.SubmitterName, FieldStorage.Yes);
			Store(x => x.LastUpdatedByName, FieldStorage.Yes);
			Store(x => x.CreatedByName, FieldStorage.Yes);
			Store(x => x.Status, FieldStorage.Yes);
			Store(x => x.StatusDate, FieldStorage.Yes);
			Store(x => x.Notes, FieldStorage.Yes);
			Store(x => x.CauseNumber, FieldStorage.Yes);
			Store(x => x.ControlNumber, FieldStorage.Yes);
			Store(x => x.DateCreated, FieldStorage.Yes);
			Store(x => x.PlaintiffStyling, FieldStorage.Yes);
			Store(x => x.DefendantStyling, FieldStorage.Yes);

			Index(x => x.KeywordSearchText, FieldIndexing.Search);
		}
	}

	[RavenDbCollectionName("SuitCaseEFileFilingDetail")]
	public class SuitCaseEFileFilingDetail : RavenAggregateRoot, IRavenIndexObject
	{
        private DateTime _statusDate;
        private DateTime _lastUpdatedAt;
        private DateTime _dateCreated;
        public string CaseDetails => (CauseNumber ?? ControlNumber) + ": " + PlaintiffStyling + " vs. " + DefendantStyling;
		public string DefendantStyling { get; set; }
		public string PlaintiffStyling { get; set; }
		public string ControlNumber { get; set; }
		public string CauseNumber { get; set; }
		public int CreatedById { get; set; }
		public int EnvelopeId { get; set; }
		public string EnvelopeNumber { get; set; }
		public string FilingDetails { get; set; }
		public int FilingId { get; set; }
		public string Notes { get; set; }
		public EFileTexasFilingStatus Status { get; set; }
        public DateTime StatusDate
        {
            get => _statusDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _statusDate = value;
        }
        public string SubmitterName { get; set; }
		public int CaseId { get; set; }
		public string CreatedByName { get; set; }
        public DateTime LastUpdatedAt
        {
            get => _lastUpdatedAt.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _lastUpdatedAt = value;
        }
        public string KeywordSearchText { get; set; }
		public int DocumentId { get; set; }
		public int FilingCountyId { get; set; }
		public int FilingCourtId { get; set; }
        public DateTime DateCreated
        {
            get => _dateCreated.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
            set => _dateCreated = value;
        }
        public string LastUpdatedByName { get; set; }

        public override int GetDbId()
		{
			return FilingId;
		}
	}
}