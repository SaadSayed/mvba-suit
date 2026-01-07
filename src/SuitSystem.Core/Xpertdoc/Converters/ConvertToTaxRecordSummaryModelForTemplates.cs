

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTaxRecordSummaryModelForTemplates : RequestHandler<ConvertToTaxRecordSummaryModelForTemplates.Request, PlaintiffTaxRecordSummaryModelForTemplates>
	{
		
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<PlaintiffTaxRecordSummaryModelForTemplates>
		{
			public NonMvbaClientTract Source { get; }

			public Request([NotNull] NonMvbaClientTract source)
			{
				Source = source;
			}
		}
		public static PlaintiffTaxRecordSummaryModelForTemplates Convert(NonMvbaClientTract source)
		{
			var totalDue = source.TotalDue;
			if (source.AmountNotProvided)
			{
				totalDue = null;
			}
			else if (source.NoTaxesDue)
			{
				totalDue = 0;
			}

			var taxRecordSummary = new PlaintiffTaxRecordSummaryModelForTemplates
				                       {
					                       Name = source.Party.Name,
					                       TotalAmountDue = totalDue?.RoundUpToNearestPenny(),
					                       TotalNextAmountDue = totalDue?.RoundUpToNearestPenny(),
										   AmountNotProvided = source.AmountNotProvided,
										   NoTaxesDue = source.NoTaxesDue,
					                       YearsDue = source.NoTaxesDue || source.AmountNotProvided ? null : source.TaxYear
				                       };
			return taxRecordSummary;
		}

		protected override PlaintiffTaxRecordSummaryModelForTemplates Handle(Request request)
		{
			return Convert(request.Source);
		}
	}
}