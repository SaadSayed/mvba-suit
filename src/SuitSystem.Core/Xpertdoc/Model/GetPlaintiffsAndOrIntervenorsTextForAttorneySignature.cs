using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Xpertdoc.Model
{
	[UsedImplicitly]
	public sealed class GetPlaintiffsAndOrIntervenorsTextForOurAttorneySignature : RequestHandler<GetPlaintiffsAndOrIntervenorsTextForOurAttorneySignature.Request, string>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<string>
		{
			public IEnumerable<PartyModelForTemplates> Plaintiffs { get; }
			public IEnumerable<PartyModelForTemplates> Intervenors { get; }
			public DocumentType DocumentType { get; }
			public SuitType SuitType { get; }

			public Request(IEnumerable<PartyModelForTemplates> plaintiffs, IEnumerable<PartyModelForTemplates> intervenors, DocumentType documentType, SuitType suitType)
			{
				Plaintiffs = plaintiffs;
				Intervenors = intervenors;
				DocumentType = documentType;
				SuitType = suitType;
			}
		}

		private static string Get(IEnumerable<PartyModelForTemplates> plaintiffs, IEnumerable<PartyModelForTemplates> intervenors, DocumentType documentType, SuitType suitType)
		{
			// per Aeridy: only Suit and Tax Warrant cases use the representation category
			// First check the case type. If it's Intervention, only show MVBA Intervenors.
			// If it's suit or tax warrant, check the category.
			// Plaintiffs first, then Intervenors.
			var signaturePartyType = "";
			var mvbaPlaintiffs = plaintiffs.ToList();
			if (suitType != SuitType.Intervention &&
			    documentType.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaPlaintiffs)
			{
				if (mvbaPlaintiffs.Any())
				{
					if (suitType == SuitType.TaxWarrant)
					{
						signaturePartyType = mvbaPlaintiffs.Count > 1 ? "Applicants" : "Applicant";
					}
					else
					{
						signaturePartyType = mvbaPlaintiffs.Count > 1 ? "Plaintiffs" : "Plaintiff";
					}
				}
			}

			if (suitType == SuitType.Intervention || documentType.SignatureRepresentationCategoryForMvbaAttorneys.IncludeMvbaIntervenors)
			{
				var mvbaIntervenors = intervenors.ToList();
				if (mvbaIntervenors.Any())
				{
					if (signaturePartyType.Length > 0)
					{
						signaturePartyType += " and ";
					}

					signaturePartyType += mvbaIntervenors.Count > 1 ? "Intervenors" : "Intervenor";
				}
			}

			return signaturePartyType;
		}

		protected override string Handle(Request request)
		{
			return Get(request.Plaintiffs, request.Intervenors, request.DocumentType, request.SuitType);
		}
	}
}