using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToPartyAmountModelForTemplates : RequestHandler<ConvertToPartyAmountModelForTemplates.Request, PartyAmountModelForTemplates>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<PartyAmountModelForTemplates>
		{
			[CanBeNull]
			public IntervenorTaxRecordSummaryModelForTemplates IntervenorTaxRecordSummary { get; }
			[CanBeNull]
			public CoPlaintiffTaxRecordSummaryModelForTemplates CoPlaintiffTaxRecordSummary { get; }
			[CanBeNull]
			public PlaintiffTaxRecordSummaryModelForTemplates PlaintiffTaxRecordSummary { get; }

			public Request([NotNull] PlaintiffTaxRecordSummaryModelForTemplates plaintiffTaxRecordSummary)
			{
				PlaintiffTaxRecordSummary = plaintiffTaxRecordSummary;
			}
			public Request([NotNull] IntervenorTaxRecordSummaryModelForTemplates intervenorTaxRecordSummary)
			{
				IntervenorTaxRecordSummary = intervenorTaxRecordSummary;
			}
			public Request([NotNull] CoPlaintiffTaxRecordSummaryModelForTemplates coPlaintiffTaxRecordSummary)
			{
				CoPlaintiffTaxRecordSummary = coPlaintiffTaxRecordSummary;
			}
		}

		private static PartyAmountModelForTemplates Convert(PlaintiffTaxRecordSummaryModelForTemplates plaintiffTaxRecordSummary)
		{
			var partyAmount = new PartyAmountModelForTemplates
				                  {
					                  TaxAmount = plaintiffTaxRecordSummary.TotalAmountDue.FormatAsDollarValue(),
					                  TaxAmountNext = plaintiffTaxRecordSummary.TotalNextAmountDue.FormatAsDollarValue(),
					                  TaxAmountThirdMonth = plaintiffTaxRecordSummary.TotalThirdMonthAmountDue.FormatAsDollarValue(),
					                  TaxAmountFourthMonth = plaintiffTaxRecordSummary.TotalFourthMonthAmountDue.FormatAsDollarValue(),
					                  Balance = plaintiffTaxRecordSummary.TotalAmountDue.FormatAsDollarValue(),
					                  Name = plaintiffTaxRecordSummary.Name,
					                  Address = plaintiffTaxRecordSummary.Address,
					                  Contact = plaintiffTaxRecordSummary.TaxCollectorName,
					                  ContactTitle = plaintiffTaxRecordSummary.TaxCollectorTitle
				                  };
			return partyAmount;
		}

		private static PartyAmountModelForTemplates Convert(IntervenorTaxRecordSummaryModelForTemplates intervenorTaxRecordSummary)
		{
			var partyAmount = new PartyAmountModelForTemplates
				                  {
					                  TaxAmount = intervenorTaxRecordSummary.TotalAmountDue.FormatAsDollarValue(),
					                  TaxAmountNext = intervenorTaxRecordSummary.TotalNextAmountDue.FormatAsDollarValue(),
					                  TaxAmountThirdMonth = intervenorTaxRecordSummary.TotalThirdMonthAmountDue.FormatAsDollarValue(),
					                  TaxAmountFourthMonth = intervenorTaxRecordSummary.TotalFourthMonthAmountDue.FormatAsDollarValue(),
					                  Balance = intervenorTaxRecordSummary.TotalAmountDue.FormatAsDollarValue(),
					                  Name = intervenorTaxRecordSummary.Name,
					                  Address = intervenorTaxRecordSummary.Address,
					                  Contact = intervenorTaxRecordSummary.TaxCollectorName,
					                  ContactTitle = intervenorTaxRecordSummary.TaxCollectorTitle
				                  };
			return partyAmount;
		}

		private static PartyAmountModelForTemplates Convert(CoPlaintiffTaxRecordSummaryModelForTemplates taxRecordSummary)
		{
			var partyAmount = new PartyAmountModelForTemplates
				                  {
					                  TaxAmount = taxRecordSummary.TotalAmountDue.FormatAsDollarValue(),
					                  TaxAmountNext = taxRecordSummary.TotalNextAmountDue.FormatAsDollarValue(),
					                  TaxAmountThirdMonth = taxRecordSummary.TotalThirdMonthAmountDue.FormatAsDollarValue(),
					                  TaxAmountFourthMonth = taxRecordSummary.TotalFourthMonthAmountDue.FormatAsDollarValue(),
					                  Balance = taxRecordSummary.TotalAmountDue.FormatAsDollarValue(),
					                  Name = taxRecordSummary.Name,
					                  Address = taxRecordSummary.Address,
					                  Contact = taxRecordSummary.TaxCollectorName,
					                  ContactTitle = taxRecordSummary.TaxCollectorTitle
				                  };
			return partyAmount;
		}

		protected override PartyAmountModelForTemplates Handle(Request request)
		{
			if (!(request.PlaintiffTaxRecordSummary is null))
			{
				return Convert(request.PlaintiffTaxRecordSummary);
			}
			if (!(request.IntervenorTaxRecordSummary is null))
			{
				return Convert(request.IntervenorTaxRecordSummary);
			}

			return Convert(request.CoPlaintiffTaxRecordSummary);
		}
	}
}