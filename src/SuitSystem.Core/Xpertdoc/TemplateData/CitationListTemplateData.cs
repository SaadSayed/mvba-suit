using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Xpertdoc.TemplateData
{
	[Serializable]
	public class CitationListTemplateData : IXpertdocTemplateData
	{
        public IList<CaseListing> Cases { get; set; } = new List<CaseListing>();
        public CitationListFormData FormData { get; set; }
		public string TemplateClassName { get; set; }
		public string TemplateDllPath { get; set; }
		public string OutputPath { get; set; }
		public DateTime CurrentDate { get; set; }
	}

	[Serializable]
	public class CitationListFormData
	{
		public string SuitTypes { get; set; }
		public string Jurisdictions { get; set; }
		public string Counties { get; set; }
		public string FilingDateRange { get; set; }
		public string JudgmentDateRange { get; set; }
		public string CreateDateRange { get; set; }
		public string Courts { get; set; }
		public string CaseStatus { get; set; }
		public string JudgmentTypes { get; set; }
		public string Outcomes { get; set; }
		public string ShouldBeDeleted { get; set; }
		public string SortBy { get; set; }
		public bool HasSuitTypes => !SuitTypes.IsNullOrEmpty(true);
		public bool HasJurisdictions => !Jurisdictions.IsNullOrEmpty(true);
		public bool HasCounties => !Counties.IsNullOrEmpty(true);
		public bool HasJudgmentDateRange => !JudgmentDateRange.IsNullOrEmpty(true);
		public bool HasCreateDateRange => !CreateDateRange.IsNullOrEmpty(true);
		public bool HasFilingDateRange => !FilingDateRange.IsNullOrEmpty(true);
		public bool HasCourts => !Courts.IsNullOrEmpty(true);
		public bool HasCaseStatus => !CaseStatus.IsNullOrEmpty(true);
		public bool HasJudgmentTypes => !JudgmentTypes.IsNullOrEmpty(true);
		public bool HasOutcomes => !Outcomes.IsNullOrEmpty(true);
		public bool HasShouldBeDeleted => !ShouldBeDeleted.IsNullOrEmpty(true);
		public bool HasSortBy => !SortBy.IsNullOrEmpty(true);
	}
	
	[UsedImplicitly]
	public sealed class ConvertToCitationListTemplateData : RequestHandler<ConvertToCitationListTemplateData.Request, CitationListTemplateData>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToCitationListTemplateData(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<CitationListTemplateData>
		{
			[NotNull]
			public IEnumerable<CaseListing> Cases { get; }
			[NotNull]
			public CitationListFormData FormData { get; }

			public Request([NotNull] IEnumerable<CaseListing> cases, [NotNull] CitationListFormData formData)
			{
				Cases = cases;
				FormData = formData;
			}
		}

		private CitationListTemplateData ConvertCases(IEnumerable<CaseListing> cases, CitationListFormData formData)
		{
			var templateData = new CitationListTemplateData
			{
				Cases = cases.ToList(),
				CurrentDate = _mediator.CurrentDateTime(),
				FormData = formData
			};
			return templateData;
		}

		protected override CitationListTemplateData Handle(Request request)
		{
			return ConvertCases(request.Cases, request.FormData);
		}
	}
}