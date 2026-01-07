using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToBankruptcyTaxClaimModelForTemplates : RequestHandler<ConvertToBankruptcyTaxClaimModelForTemplates.Request, BankruptcyTaxClaimModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToBankruptcyTaxClaimModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<BankruptcyTaxClaimModelForTemplates>
		{
			public BankruptcyPropertyAccount Source { get; }
			public IList<IBankruptcyTaxRecord> BankruptcyTaxRecords { get; }

			public Request([NotNull] BankruptcyPropertyAccount source, [NotNull] IList<IBankruptcyTaxRecord> bankruptcyTaxRecords)
			{
				Source = source;
				BankruptcyTaxRecords = bankruptcyTaxRecords;
			}
		}

		private BankruptcyTaxClaimModelForTemplates Convert(BankruptcyPropertyAccount source, IList<IBankruptcyTaxRecord> bankruptcyTaxRecords)
		{
			var bankruptcyTract = source.BankruptcyTract;
			var propertyAccount = new BankruptcyTaxClaimModelForTemplates
				                      {
					                      AccountNumber = source.AccountNumber,
					                      LegalDescription = bankruptcyTract.LegalDescription,
					                      AccountType = source.AccountType.Key,
					                      AssessedName = bankruptcyTract.AssessedName,
					                      SitusAddress = bankruptcyTract.SitusAddress is null ? "" : bankruptcyTract.SitusAddress.FormatUsingCommaSeparator(),
					                      JurisdictionCode = source.Jurisdiction.JurisdictionCode,
					                      SubTotal = _mediator.Send(new ConvertToSubTotalModelForTemplates.Request(bankruptcyTaxRecords.ToList())).Result,
					                      TaxYearSubTotals = _mediator.Send(new ConvertToTaxYearSubTotalModelForTemplatesList.Request(bankruptcyTaxRecords)).Result
				                      };
			propertyAccount.HasEstimatedTaxes = propertyAccount.TaxYearSubTotals.Any(x => x.HasEstimatedTaxes);
			return propertyAccount;
		}

		protected override BankruptcyTaxClaimModelForTemplates Handle(Request request)
		{
			return Convert(request.Source, request.BankruptcyTaxRecords);
		}
	}
}