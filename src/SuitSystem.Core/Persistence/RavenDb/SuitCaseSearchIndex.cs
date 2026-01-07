using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using Raven.Client.Documents.Indexes;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Persistence.RavenDb
{
	public class SuitCaseSearchIndex : AbstractIndexCreationTask<RavenSuitCase, SuitCaseSearchIndex.SuitCaseSearchFields>
	{
		public SuitCaseSearchIndex()
		{
			Map = suitCases =>
				from suitCase in suitCases
				select new SuitCaseSearchFields
				       {
						   Id = suitCase.Id,
					       CaseId = suitCase.CaseId,
						   SuitType = suitCase.SuitType,
						   FilingCountyId = suitCase.FilingCountyId,
						   CauseNumber = suitCase.CauseNumber,
						   Jurisdictions = suitCase.Jurisdictions,
						   FilingCourtId = suitCase.FilingCourtId,
						   CaseStatus = suitCase.CaseStatus,
						   JudgmentType = suitCase.JudgmentType,
						   DateFiled = suitCase.DateFiled,
						   CreateDate = suitCase.CreateDate,
                           CreateDate_DateOnly = suitCase.CreateDate.Date,
						   JudgmentDate = suitCase.JudgmentDate,
						   MinCitationDate = suitCase.MinCitationDate,
						   CauseNumberWithoutPunctuation = suitCase.CauseNumberWithoutPunctuation,
					       CauseNumberWithFallBackControlNumber = suitCase.CauseNumberWithFallBackControlNumber,
					       DateFiledWithFallBackDateCreated = suitCase.DateFiledWithFallBackDateCreated,
                           DateFiledWithFallBackDateCreated_DateOnly = suitCase.DateFiledWithFallBackDateCreated.Date,
						   ControlNumber = suitCase.ControlNumber,
						   CauseListControlNumber = suitCase.CauseListControlNumber,
						   DefendantStyling = suitCase.DefendantStyling,
						   PlaintiffStyling = suitCase.PlaintiffStyling,
					       Inactive = suitCase.Inactive,
						   AnswerIds = suitCase.AnswerIds,
						   BankruptcyCaseNumbers = suitCase.BankruptcyCaseNumbers,
						   BankruptcyCaseIds = suitCase.BankruptcyCaseIds,
						   LastOutcomes = suitCase.LastOutcomes,
						   AllOutcomes = suitCase.AllOutcomes,
						   CitationDates = suitCase.CitationDates,
						   CitationServiceTypes = suitCase.CitationServiceTypes,
					       LastCitationCreateDate = suitCase.LastCitationCreateDate,
						   ShouldBeDeleted = suitCase.ShouldBeDeleted,
					       LastModified = MetadataFor(suitCase).Value<DateTime>("Last-Modified"),
						   CaseAlert = suitCase.CaseAlert,
                           LegalAssistantKey = suitCase.LegalAssistantKey
				       };
			Analyzers = new Dictionary<Expression<Func<SuitCaseSearchFields, object>>, string>
			            {
							// see: http://ravendb.net/docs/client-api/querying/static-indexes/configuring-index-options
				            { x => x.CauseNumber, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.CauseNumberWithoutPunctuation, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.CauseNumberWithFallBackControlNumber, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.ControlNumber, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.CauseListControlNumber, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.DefendantStyling, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.PlaintiffStyling, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.AnswerIds, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.BankruptcyCaseIds, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.BankruptcyCaseNumbers, "Lucene.Net.Analysis.Standard.StandardAnalyzer" },
				            { x => x.LegalAssistantKey, "Lucene.Net.Analysis.Standard.StandardAnalyzer" }
			            };
			Index(x=>x.LastModified, FieldIndexing.Search);
			Index(x=>x.MinCitationDate, FieldIndexing.Search);
            Index(x => x.DateFiledWithFallBackDateCreated_DateOnly, FieldIndexing.Exact); 
            Index(x => x.CreateDate_DateOnly, FieldIndexing.Exact);
		}

		public class SuitCaseSearchFields : SuitCaseIndexObjectPrimaryKey, IHaveLastModified
		{
            private DateTime? _dateFiled;
            private DateTime _createDate;
            private DateTime _createDateDateOnly;
            private DateTime? _lastCitationCreateDate;
            private DateTime? _judgmentDate;
            private DateTime _dateFiledWithFallBackDateCreated;
            private DateTime _dateFiledWithFallBackDateCreatedDateOnly;
            private DateTime? _minCitationDate;
            private DateTime _lastModified;
            private DateTime[] _citationDates;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string AnswerIds { get; set; } = null;
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            public DateTime[] CitationDates
            {
                get => _citationDates.Select(x=>x.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC()).ToArray();
                set => _citationDates = value;
            }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string SuitType { get; set; } = null;
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int FilingCountyId { get; set; }
            [CanBeNull]
			public string CauseNumber { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public int FilingCourtId { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            public string[] Jurisdictions { get; set; } = {};
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string CaseStatus { get; set; } = null;
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
            [CanBeNull]
			public string JudgmentType { get; set; }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? DateFiled
            {
                get => _dateFiled.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _dateFiled = value;
            }
            public DateTime CreateDate
            {
                get => _createDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _createDate = value;
            }
            public DateTime CreateDate_DateOnly
            {
                get => _createDateDateOnly.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _createDateDateOnly = value;
            } // used for sorting
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? LastCitationCreateDate
            {
                get => _lastCitationCreateDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _lastCitationCreateDate = value;
            }
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime? JudgmentDate
            {
                get => _judgmentDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _judgmentDate = value;
            }
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string BankruptcyCaseNumbers { get; set; } = null;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string BankruptcyCaseIds { get; set; } = null;
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public bool ShouldBeDeleted { get; set; }
            // ReSharper disable once AssignNullToNotNullAttribute
            public string Id { get; set; } = null;
            public DateTime LastModified
            {
                get => _lastModified.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _lastModified = value;
            }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [CanBeNull]
            public string CaseAlert { get; set; }
            [CanBeNull]
            public string PlaintiffStyling { get; set; }
            [CanBeNull]
            public string DefendantStyling { get; set; }
            [CanBeNull]
            public string CauseListControlNumber { get; set; }
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string ControlNumber { get; set; } = null;
            [NotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string CauseNumberWithFallBackControlNumber { get; set; } = null;
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
            public DateTime DateFiledWithFallBackDateCreated
            {
                get => _dateFiledWithFallBackDateCreated.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _dateFiledWithFallBackDateCreated = value;
            }
            public DateTime DateFiledWithFallBackDateCreated_DateOnly
            {
                get => _dateFiledWithFallBackDateCreatedDateOnly.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _dateFiledWithFallBackDateCreatedDateOnly = value;
            } // used for sorting
            [CanBeNull]
            public string CauseNumberWithoutPunctuation { get; set; }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            public string[] LastOutcomes { get; set; } = {};
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            public string[] AllOutcomes { get; set; } = {};
			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			public bool Inactive { get; set; }
            public DateTime? MinCitationDate
            {
                get => _minCitationDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC();
                set => _minCitationDate = value;
            }
            // ReSharper disable once UnusedAutoPropertyAccessor.Global
            [NotNull]
            public string[] CitationServiceTypes { get; set; } = {};
            [CanBeNull]
            public string LegalAssistantKey { get; set; }
        }
	}
}