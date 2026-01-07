using System;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
	public class EFileTexasEnvelopeStatus : NamedConstant<EFileTexasEnvelopeStatus>
	{
		public static readonly EFileTexasEnvelopeStatus Draft = new EFileTexasEnvelopeStatus("draft", "Draft", x => x.DateSent is null && x.DateQueued is null);
		public static readonly EFileTexasEnvelopeStatus Queued = new EFileTexasEnvelopeStatus("queued", "Transmitting", x => x.DateSent is null && !(x.DateQueued is null));
		public static readonly EFileTexasEnvelopeStatus Submitted = new EFileTexasEnvelopeStatus("submitted", "Queued for review by the clerk", x => !(x.DateSent is null));

		private EFileTexasEnvelopeStatus(string key, string description, Func<EFileTexasCaseFilingEnvelope, bool> isMatch)
		{
			Description = description;
			IsMatch = isMatch;
			Add(key, this);
		}

		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public string Description { get; }
		// ReSharper disable once MemberCanBePrivate.Global
		public Func<EFileTexasCaseFilingEnvelope, bool> IsMatch { get; }

		public static EFileTexasEnvelopeStatus GetFor(EFileTexasCaseFilingEnvelope envelope)
		{
			return GetAll().First(x => x.IsMatch(envelope));
		}
	}

	public class EFileTexasFilingStatus : NamedConstant<EFileTexasFilingStatus>
	{
		public static readonly EFileTexasFilingStatus Accepted = new EFileTexasFilingStatus("accepted", "Filing has been accepted by the court");
		public static readonly EFileTexasFilingStatus Cancelled = new EFileTexasFilingStatus("cancelled", "Filing has been cancelled");
		public static readonly EFileTexasFilingStatus Correction = new EFileTexasFilingStatus("correction",  "Filing has been returned for correction");
		public static readonly EFileTexasFilingStatus Deferred = new EFileTexasFilingStatus("deferred",  "Filing has been deferred for later review");
		public static readonly EFileTexasFilingStatus Error = new EFileTexasFilingStatus("error", "Filing is in an error state");
		public static readonly EFileTexasFilingStatus Rejected = new EFileTexasFilingStatus("rejected",  "Filing has been rejected");
		public static readonly EFileTexasFilingStatus Reviewed = new EFileTexasFilingStatus("reviewed",  "Filing has been reviewed");
		public static readonly EFileTexasFilingStatus Served = new EFileTexasFilingStatus("served",  "Filing has been served");
		public static readonly EFileTexasFilingStatus Failed = new EFileTexasFilingStatus("failed",  "Filing submission has failed");
		public static readonly EFileTexasFilingStatus Submitted = new EFileTexasFilingStatus("submitted",  "Queued for review by the clerk");
		public static readonly EFileTexasFilingStatus Submitting = new EFileTexasFilingStatus("submitting", "Transmitting");
		public static readonly EFileTexasFilingStatus UnderReview = new EFileTexasFilingStatus("under-review",  "Filing is under review");
		public static readonly EFileTexasFilingStatus Draft = new EFileTexasFilingStatus("draft", "Draft");

		private EFileTexasFilingStatus(string key, string description)
		{
			Description = description;
			Add(key, this);
		}

		public string Description { get; }
    }

    public class EFileTexasEnvelopeServiceType : NamedConstant<EFileTexasEnvelopeServiceType>
    {
        public static readonly EFileTexasEnvelopeServiceType FileAndServe = new EFileTexasEnvelopeServiceType("efile-and-serve", "File and Serve");
        public static readonly EFileTexasEnvelopeServiceType ServiceOnly = new EFileTexasEnvelopeServiceType("service-only", "Service Only");

        private EFileTexasEnvelopeServiceType(string key, string description)
        {
            Description = description;
            Add(key, this);
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public string Description { get; }
        // ReSharper disable once MemberCanBePrivate.Global
    }
}