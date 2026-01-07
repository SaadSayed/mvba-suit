using System;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTitleResearchFeeSummaryModelForTemplates : RequestHandler<ConvertToTitleResearchFeeSummaryModelForTemplates.Request, TitleResearchFeeSummaryModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToTitleResearchFeeSummaryModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TitleResearchFeeSummaryModelForTemplates>
		{
			public Case Source { get; }

			public Request(Case source)
			{
				Source = source;
			}
		}

		public TitleResearchFeeSummaryModelForTemplates Convert(Case source)
		{
			var jurisdiction = source.Tracts
									 .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
			                         .Select(x => x.Jurisdiction)
			                         .FirstOrDefault(x => x.CollectsTitleResearchFee);
			var caseFee = source.CaseFees.FirstOrDefault(x => x.Type == SuitCaseFeeType.TitleResearchFee).ToNonNull();
			if (jurisdiction is null)
			{
				return new TitleResearchFeeSummaryModelForTemplates
					       {
						       Name = SystemDefaults.CompanyName,
						       MailingAddress = SystemDefaults.CompanyMailingAddress,
						       TotalAmountDue = caseFee.Amount,
						       HasValue = caseFee.Amount > 0,
						       Paid = caseFee.Paid
					       };
			}
			return new TitleResearchFeeSummaryModelForTemplates
				       {
					       Name = jurisdiction.ContractLongName,
					       MailingAddress = _mediator.ToContactDetails(jurisdiction.MailingAddress).FormatUsingSeparator(", "),
					       TotalAmountDue = caseFee.Amount,
					       HasValue = caseFee.Amount > 0,
					       Paid = caseFee.Paid
				       };
		}

		protected override TitleResearchFeeSummaryModelForTemplates Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}