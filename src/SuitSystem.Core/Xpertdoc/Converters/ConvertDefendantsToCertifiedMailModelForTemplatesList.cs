using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertDefendantsToCertifiedMailModelForTemplatesList : RequestHandler<ConvertDefendantsToCertifiedMailModelForTemplatesList.Request, IEnumerable<CertifiedMailModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertDefendantsToCertifiedMailModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<IEnumerable<CertifiedMailModelForTemplates>>
		{
			public IEnumerable<Defendant> Source { get; }
			public bool UseMailingAddress { get; }
			public bool IncludeAliasesAndInformation { get; }

			public Request(IEnumerable<Defendant> source, bool useMailingAddress, bool includeAliasesAndInformation)
			{
				Source = source;
				UseMailingAddress = useMailingAddress;
				IncludeAliasesAndInformation = includeAliasesAndInformation;
			}
		}

		public CertifiedMailModelForTemplates Convert(Defendant source, bool useMailingAddress, bool includeAliasesAndInformation)
		{
			var @case = source.Case;
			var defendantAddress = _mediator.Send(new GetDefendantAddress.Request(source, useMailingAddress)).Result;
			var certifiedMailDefendant = new CertifiedMailModelForTemplates
				                             {
					                             Name = source.GetDescriptionNoBusinessDescription(includeAliasesAndInformation).ToString(),
					                             ServicePartyDescription = !useMailingAddress ? source.GetServicePartyDescription() : "",
					                             HasServiceParty = !useMailingAddress && source.GetServicePartyDescription().Length > 0,
					                             Address = _mediator.Send(new ConvertToContactDetails.Request(defendantAddress)).Result,
					                             CauseNumber = @case.GetCaseNumber(),
					                             PlaintiffStyling = @case.PlaintiffStyling,
					                             DefendantStyling = @case.DefendantStyling
				                             };
			return certifiedMailDefendant;
		}

		public IEnumerable<CertifiedMailModelForTemplates> Convert(IEnumerable<Defendant> source, bool useMailingAddress, bool includeAliasesAndInformation)
		{
			var defendantsGroupedByCase = source.ToList()
			                                    .GroupBy(x => x.Case)
			                                    .Select(GetCaseDefendants);

			var certifiedMailDefendants = new List<CertifiedMailModelForTemplates>();
			defendantsGroupedByCase.ForEach(y =>
				{
					var certifiedMailDefendant = new CertifiedMailModelForTemplates();
					y.Defendants.ForEach(x =>
						{
							certifiedMailDefendant = Convert(x, useMailingAddress, includeAliasesAndInformation);
							certifiedMailDefendants.Add(certifiedMailDefendant);
						});
					certifiedMailDefendant.AddPageBreakForDefendantsGroupedByCase = true;
				});
			return certifiedMailDefendants;
		}

        private static CaseDefendants GetCaseDefendants(IGrouping<Case, Defendant> x)
        {
            return new CaseDefendants
            {
                Case = x.Key,
                Defendants = x.ToList()
            };
        }

        private class CaseDefendants
		{
			public Case Case { [UsedImplicitly] private get; set; }
			public List<Defendant> Defendants { get; set; }
		}

		protected override IEnumerable<CertifiedMailModelForTemplates> Handle(Request request)
		{
			return Convert(request.Source, request.UseMailingAddress, request.IncludeAliasesAndInformation);
		}
	}
}