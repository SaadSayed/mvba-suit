using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToLetterAttorneyModelForTemplatesList : RequestHandler<ConvertToLetterAttorneyModelForTemplatesList.Request, IList<LetterAttorneyModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToLetterAttorneyModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<LetterAttorneyModelForTemplates>>
		{
			public IEnumerable<CaseAttorney> Source { get; }
			public int? TaxYearToBeExcluded { get; }
			public int NumberOfInLineTracts { get; }
			public DocumentType DocumentType { get; }
			public SettingLocationType SettingLocationType { get; }
			public string TrialCourt { get; }
			public CourtType TrialCourtType { get; }
			public string OtherLocation { get; }

			public Request([NotNull] IEnumerable<CaseAttorney> source, int? taxYearToBeExcluded, int numberOfInLineTracts, [NotNull] DocumentType documentType, [CanBeNull] SettingLocationType settingLocationType, [CanBeNull] string trialCourt, [NotNull] CourtType trialCourtType, [CanBeNull] string otherLocation)
			{
				Source = source;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				NumberOfInLineTracts = numberOfInLineTracts;
				DocumentType = documentType;
				SettingLocationType = settingLocationType;
				TrialCourt = trialCourt;
				TrialCourtType = trialCourtType;
				OtherLocation = otherLocation;
			}
		}

		private List<LetterAttorneyModelForTemplates> Convert(IEnumerable<CaseAttorney> source, int? taxYearToBeExcluded, int numberOfInLineTracts, DocumentType documentType, SettingLocationType settingLocationType, string trialCourt, CourtType trialCourtType, string otherLocation)
		{
			var letterAttorneys = source
				.Select(x => _mediator.Send(new ConvertToLetterAttorneyModelForTemplates.Request(x, taxYearToBeExcluded, numberOfInLineTracts, documentType, settingLocationType, trialCourt, trialCourtType, otherLocation)).Result)
				.ToList();
			if (letterAttorneys.Any())
			{
				letterAttorneys.Last().AddPageBreak = false;
			}
			return letterAttorneys;
		}

		protected override IList<LetterAttorneyModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.TaxYearToBeExcluded, request.NumberOfInLineTracts, request.DocumentType, request.SettingLocationType, request.TrialCourt, request.TrialCourtType, request.OtherLocation);
		}
	}
}