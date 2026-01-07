using System;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToAttorneyModelForNoticeOfSaleCoverLetter : RequestHandler<ConvertToAttorneyModelForNoticeOfSaleCoverLetter.Request, AttorneyModelForNoticeOfSaleCoverLetter>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToAttorneyModelForNoticeOfSaleCoverLetter(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<AttorneyModelForNoticeOfSaleCoverLetter>
		{
			public CaseAttorney Source { get; }

			public Request([NotNull] CaseAttorney source)
			{
				Source = source;
			}
		}

		public AttorneyModelForNoticeOfSaleCoverLetter Convert(CaseAttorney source)
		{
			var defendantNames = source.Defendants.Select(x => x.Name).ToList();
			var @case = source.Case.ToNonNull();
			var jurisdiction = source.Case.ActiveTracts
				.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
				.Select(x => x.Jurisdiction)
				.FirstOrDefault()
				.ToNonNull();
			var attorney = new AttorneyModelForNoticeOfSaleCoverLetter
			               {
				               Name = source.Attorney.Name,
				               Address = _mediator.ToContactDetails(source.Attorney.Address),
				               MvbaContact = _mediator.Send(new ConvertToMvbaContactModelForTemplates.Request(jurisdiction)).Result,
				               CaseDetails = _mediator.Send(new ConvertToCaseDetailsModelForTemplates.Request(@case)).Result,
				               LetterHeadOfficeAddress = jurisdiction.LetterheadOffice?.MailingAddress.ToLetterAddress() ?? "",
				               multipleDefendants = defendantNames.Count > 1,
				               Defendant = defendantNames.ToArray().CombineAsEnglishSentence()
			               };
			return attorney;
		}

		protected override AttorneyModelForNoticeOfSaleCoverLetter Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}