using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToSaleTractModelForTemplates : RequestHandler<ConvertToSaleTractModelForTemplates.Request, SaleTractModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToSaleTractModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}
		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<SaleTractModelForTemplates>
		{
			public SaleTract SaleTract { get; }

			public Request(SaleTract saleTract)
			{
				SaleTract = saleTract;
			}
		}

		private SaleTractModelForTemplates Convert(SaleTract saleTract)
		{
			var tract = saleTract.Tract;
			var sold = saleTract.Status == TractSaleStatus.Sold;
			var tractPropertyAccount = new SaleTractModelForTemplates
			{
				AccountNumber = tract.AccountNumber,
				Description = tract.LegalDescription,
				DeedReference = tract.DeedReference,
				Sold = sold,
				SitusAddress = saleTract.Tract.SitusAddress?.FormatUsingCommaSeparator()
			};
			if (saleTract.Status == TractSaleStatus.Withdrawn)
			{
				tractPropertyAccount.Purchaser = TractSaleStatus.Withdrawn.Description;
			}
			if (saleTract.Status == TractSaleStatus.Sold)
			{
				tractPropertyAccount.PurchasePrice = saleTract.PurchasePrice;
				tractPropertyAccount.PurchasePriceInDollar = saleTract.PurchasePrice == 0 ? "" : saleTract.PurchasePrice.FormatAsDollarValue();
				tractPropertyAccount.Purchaser = saleTract.PurchaserName;
				tractPropertyAccount.PurchaserAddress = _mediator.ToContactDetails(saleTract.PurchaserAddress);
			}
			if (saleTract.Status == TractSaleStatus.BidInTrust)
			{
				tractPropertyAccount.Purchaser = saleTract.Trustee;
				tractPropertyAccount.PurchaserAddress = _mediator.ToContactDetails(saleTract.PurchaserAddress);
			}
			return tractPropertyAccount;
		}

		protected override SaleTractModelForTemplates Handle(Request request)
		{
			return Convert(request.SaleTract);
		}
	}
}