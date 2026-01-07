using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertAttorneysToCertifiedMailModelForTemplatesList : RequestHandler<ConvertAttorneysToCertifiedMailModelForTemplatesList.Request, IEnumerable<CertifiedMailModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public ConvertAttorneysToCertifiedMailModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<CertifiedMailModelForTemplates>>
		{
			public IReadOnlyList<CaseAttorney> Source { get; }

			public Request(IReadOnlyList<CaseAttorney> source)
			{
				Source = source;
			}
		}

		public IEnumerable<CertifiedMailModelForTemplates> Convert(IReadOnlyList<CaseAttorney> source)
		{
			if (source is null || source.Count == 0)
			{
				return new List<CertifiedMailModelForTemplates>();
			}
			var caseAttorneys = source
                .GroupBy(x => x.Case)
                .Select(GetCaseAttorneys);
			var certifiedMailAttorneys = new List<CertifiedMailModelForTemplates>();
			caseAttorneys.ForEach(y =>
				{
					var certifiedMailAttorney = new CertifiedMailModelForTemplates();
					y.Attorneys.ForEach(x =>
						{
							certifiedMailAttorney = Convert(x, y.Case);
							certifiedMailAttorneys.Add(certifiedMailAttorney);
						});
					certifiedMailAttorney.AddPageBreakForDefendantsGroupedByCase = true;
				});
			return certifiedMailAttorneys;
		}

        private static CaseAttorneys GetCaseAttorneys(IGrouping<Case, CaseAttorney> x)
        {
            return new CaseAttorneys
            {
                Case = x.Key,
                Attorneys = x.Select(attorney => attorney.Attorney).ToList()
            };
        }

        public CertifiedMailModelForTemplates Convert(NonMvbaAttorney attorney, Case @case)
		{
			return new CertifiedMailModelForTemplates
				       {
					       Name = $"{attorney.Name}, Attorney at Law",
					       ServicePartyDescription = attorney.FirmName,
					       HasServiceParty = !string.IsNullOrEmpty(attorney.FirmName),
					       Address = _mediator.ToContactDetails(attorney.Address),
					       CauseNumber = @case.GetCaseNumber(),
					       PlaintiffStyling = @case.PlaintiffStyling,
					       DefendantStyling = @case.DefendantStyling
				       };
		}

		private class CaseAttorneys
		{
			public List<NonMvbaAttorney> Attorneys { get; set; }
			public Case Case { get; set; }
		}

		protected override IEnumerable<CertifiedMailModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}