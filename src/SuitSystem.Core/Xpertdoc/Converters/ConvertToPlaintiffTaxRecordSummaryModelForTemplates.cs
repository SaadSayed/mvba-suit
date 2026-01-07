using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	public sealed class ConvertToPlaintiffTaxRecordSummaryModelForTemplates : RequestHandler<ConvertToPlaintiffTaxRecordSummaryModelForTemplates.Request, PlaintiffTaxRecordSummaryModelForTemplates>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<PlaintiffTaxRecordSummaryModelForTemplates>
		{
			public string Name { get; }
			public IList<IConvertibleToTaxRecordDto> Source { get; }

			public Request(string name, IList<IConvertibleToTaxRecordDto> source)
			{
				Name = name;
				Source = source;
			}
		}

		public static PlaintiffTaxRecordSummaryModelForTemplates Convert(string name, IList<IConvertibleToTaxRecordDto> source)
		{
			var jurisdiction = source.Select(x => x.Subjurisdiction).FirstOrDefault()?.Jurisdiction;
			var taxRecordSummary = new PlaintiffTaxRecordSummaryModelForTemplates
				                       {
					                       Name = name,
					                       TotalAmountDue = source.Sum(x => x.CalculatedAmounts.CurrentMonth.TotalDue).RoundUpToNearestPenny(),
					                       TotalNextAmountDue = source.Sum(x => x.CalculatedAmounts.NextMonth.TotalDue).RoundUpToNearestPenny(),
					                       TotalThirdMonthAmountDue = source.Sum(x => x.CalculatedAmounts.ThirdMonth.TotalDue).RoundUpToNearestPenny(),
					                       TotalFourthMonthAmountDue = source.Sum(x => x.CalculatedAmounts.FourthMonth.TotalDue).RoundUpToNearestPenny(),
					                       YearsDue = source.Select(x => x.TaxYear).ToArray().GroupNumbersAsText(),
					                       TaxCollectorName = jurisdiction?.TaxCollectorName,
					                       TaxCollectorTitle = jurisdiction?.TaxCollectorTitle,
					                       Address = new NameAddressModelForTemplates
						                                 {
							                                 MailingAddress = jurisdiction?.MailingAddress?.FormatUsingCommaSeparator() ?? "",
							                                 Name = jurisdiction?.PlaintiffLongName
						                                 }
				                       };
			return taxRecordSummary;
		}

		protected override PlaintiffTaxRecordSummaryModelForTemplates Handle(Request request)
		{
			return Convert(request.Name, request.Source);
		}
	}
}