using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToSetListTemplateData : RequestHandler<ConvertToSetListTemplateData.Request, SetListTemplateData>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToSetListTemplateData(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SetListTemplateData>
		{
			public Setting Source { get; }
			public IEnumerable<Case> Cases { get; }
			public bool IncludeAccountNumbers { get; }
			public DocumentType DocumentType { get; }

			public Request([NotNull] Setting source, [NotNull] IEnumerable<Case> cases, bool includeAccountNumbers, DocumentType documentType)
			{
				Source = source;
				Cases = cases;
				IncludeAccountNumbers = includeAccountNumbers;
				DocumentType = documentType;
			}
		}

		private SetListTemplateData Convert(Setting source, IEnumerable<Case> cases, bool includeAccountNumbers, DocumentType documentType)
		{
			var setListTemplateData = new SetListTemplateData
				{
					SetDate = source.SettingDate.DisplayAs_September_23_1976(),
					SetTime = source.SettingTime.GetDisplayTime(),
					IncludeAccountNumbers = includeAccountNumbers,
					JudgmentCounty = $"{source.County.Name} County",
					JudgmentCourt = source.SettingLocationType == SettingLocationType.IndividualCourt ? source.Court?.GetCourtDescription() : source.OtherLocation,
					JudgmentCases = cases
                        .Where(x => !(x.JudgmentType is null))
						.Select(x => GetJudgmentCase(documentType, x))
                        .ToList()
				};
			return setListTemplateData;
		}

        private JudgmentCase GetJudgmentCase(DocumentType documentType, Case x)
        {
            var judgmentStatus = x.JudgmentType.OrDefault().TemplateDescription;
            var lastCitation = _mediator.Send(new GetLastCitationIfByPostingOrPublication.Request(x)).Result;
            var judgmentCase = new JudgmentCase
            {
                CauseNumber = x.GetCaseNumber(),
                Answers = x.DefendantAnswers,
                HasJudgmentStatus = !string.IsNullOrEmpty(judgmentStatus),
                HasCitationByPostingOrPublication = !string.IsNullOrEmpty(lastCitation),
                CitationByPostingOrPublication = lastCitation,
                Styling = x.Styling,
                JudgmentStatus = x.JudgmentType == JudgmentType.CourtCostsJudgment
                    ? $"{judgmentStatus} ({_mediator.Send(new GetSuitCaseCourtCosts.Request(x)).Result.ToNonNull().Amount.FormatAsDollarValue()})"
                    : judgmentStatus
            };
            var nonMvbaClients = _mediator.Send(new GetPartiesForSetting.Request(x)).Result.Memoize();
            judgmentCase.HasNonMvbaClients = nonMvbaClients.Any();
            judgmentCase.NonMvbaClients = nonMvbaClients.Join("\n");

            if (documentType == DocumentType.CauseList || documentType == DocumentType.SetList)
            {
                judgmentCase.AccountNumbers = x.ActiveTracts
                    .OrderBy(y => y.DisplayOrderNumber)
                    .Select(y => y.AccountNumber)
                    .Distinct()
                    .InSetsOf(3)
                    .ToList();
            }
            else
            {
                judgmentCase.AccountNumbers = x.ActiveTracts
                    .OrderBy(y => y.DisplayOrderNumber)
                    .SelectMany(y => y.TractPropertyAccounts)
                    .Select(y => y.AccountNumber)
                    .Distinct()
                    .InSetsOf(3)
                    .ToList();
            }

            if (judgmentCase.AccountNumbers?.Any() == true)
            {
                var lastRow = judgmentCase.AccountNumbers.Last();
                while (lastRow.Count < 3)
                {
                    lastRow.Add("");
                }
            }

            return judgmentCase;
        }

        protected override SetListTemplateData Handle(Request request)
		{
			return Convert(request.Source, request.Cases, request.IncludeAccountNumbers, request.DocumentType);
		}
	}
}
