using System;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

using Defendant = SuitSystem.Core.Domain.Defendant;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToDefendantModelForNoticeOfSaleCoverLetter : RequestHandler<ConvertToDefendantModelForNoticeOfSaleCoverLetter.Request, DefendantModelForNoticeOfSaleCoverLetter>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToDefendantModelForNoticeOfSaleCoverLetter(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<DefendantModelForNoticeOfSaleCoverLetter>
		{
			public Defendant Source { get; }

			public Request([NotNull] Defendant source)
			{
				Source = source;
			}
		}

		public DefendantModelForNoticeOfSaleCoverLetter Convert(Defendant source)
		{
			var @case = source.Case.ToNonNull();
			var jurisdiction = source.GetLinkedTracts().SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).Select(x => x.Jurisdiction).FirstOrDefault().ToNonNull();
			var defendantMailingAddress = _mediator.Send(new GetDefendantMailingAddressWithFallbackToServiceAddress.Request(source)).Result;
			var defendant = new DefendantModelForNoticeOfSaleCoverLetter
				                {
					                Name = source.Name,
					                Address = _mediator.Send(new ConvertToContactDetails.Request(defendantMailingAddress)).Result,
					                MvbaContact = _mediator.Send(new ConvertToMvbaContactModelForTemplates.Request(jurisdiction)).Result,
					                CaseDetails = _mediator.Send(new ConvertToCaseDetailsModelForTemplates.Request(@case)).Result,
					                LetterHeadOfficeAddress = jurisdiction.LetterheadOffice?.MailingAddress.ToLetterAddress() ?? ""
				                };
			return defendant;
		}

		protected override DefendantModelForNoticeOfSaleCoverLetter Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}