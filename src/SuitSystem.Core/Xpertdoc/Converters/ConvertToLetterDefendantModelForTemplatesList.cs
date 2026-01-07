using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToLetterDefendantModelForTemplatesList : RequestHandler<ConvertToLetterDefendantModelForTemplatesList.Request, IList<LetterDefendantModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToLetterDefendantModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<LetterDefendantModelForTemplates>>
		{
			public IEnumerable<Defendant> Source { get; }
			public SettingLocationType SettingLocationType { get; }
			public StateCourt TrialCourt { get; }
			public CourtType TrialCourtType { get; }
			public string OtherLocation { get; }
			public int? TaxYearToBeExcluded { get; }
			public int NumberOfInLineTracts { get; }
			public DocumentType DocumentType { get; }

			public Request(IEnumerable<Defendant> source, SettingLocationType settingLocationType, StateCourt trialCourt, CourtType trialCourtType, string otherLocation, int? taxYearToBeExcluded, int numberOfInLineTracts, DocumentType documentType)
			{
				Source = source;
				SettingLocationType = settingLocationType;
				TrialCourt = trialCourt;
				TrialCourtType = trialCourtType;
				OtherLocation = otherLocation;
				TaxYearToBeExcluded = taxYearToBeExcluded;
				NumberOfInLineTracts = numberOfInLineTracts;
				DocumentType = documentType;
			}
		}

		private IList<LetterDefendantModelForTemplates> Convert(IEnumerable<Defendant> source, SettingLocationType settingLocationType, StateCourt trialCourt, CourtType trialCourtType, string otherLocation, int? taxYearToBeExcluded, int numberOfInLineTracts, DocumentType documentType)
		{
			var letterDefendants = source
				.Select(x => _mediator.Send(new ConvertToLetterDefendantModelForTemplates.Request(x, settingLocationType, trialCourt, trialCourtType, otherLocation, taxYearToBeExcluded, numberOfInLineTracts, documentType)).Result)
				.ToList();
			if (letterDefendants.Any())
			{
				letterDefendants.Last().AddPageBreak = false;
			}
			return letterDefendants;
		}

		protected override IList<LetterDefendantModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.SettingLocationType, request.TrialCourt, request.TrialCourtType, request.OtherLocation, request.TaxYearToBeExcluded, request.NumberOfInLineTracts, request.DocumentType);
		}
	}
}