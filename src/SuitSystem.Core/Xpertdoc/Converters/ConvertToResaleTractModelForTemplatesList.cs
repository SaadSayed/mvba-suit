using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToResaleTractModelForTemplatesList : RequestHandler<ConvertToResaleTractModelForTemplatesList.Request, IList<ResaleTractModelForTemplates>>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToResaleTractModelForTemplatesList(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IList<ResaleTractModelForTemplates>>
		{
			public IEnumerable<SaleTract> Tracts { get; }

			public Request([NotNull] IEnumerable<SaleTract> tracts)
			{
				Tracts = tracts;
			}
		}

		private IEnumerable<ResaleTractModelForTemplates> ConvertResaleTracts(IEnumerable<SaleTract> tracts)
		{
			foreach (var resaleTract in tracts.OrderBy(x => x.DisplayOrderNumber))
			{
				var tract = Convert(resaleTract);
				tract.BidInTrustDate = resaleTract.Tract.SaleTracts
					.OrderByDescending(x => x.Sale.SaleDate)
					.First(t => t.Status == TractSaleStatus.BidInTrust)
					.Sale.SaleDate;

				yield return tract;
			}
		}

		private ResaleTractModelForTemplates Convert(SaleTract saleTract)
		{
			var judgmentDate = saleTract.Tract.Case.JudgmentDate;
			var tract = new ResaleTractModelForTemplates
			{
				AccountNumber = saleTract.Tract.AccountNumber,
				Defendants = saleTract.Tract.Case.ActiveDefendants.Select(x => x.Name.Trim()).ToList().CombineAsEnglishSentence(),
				DefendantsWithDescription = saleTract.Tract.Case.ActiveDefendants.Select(x => x.GetDescription().ToString()).ToList().CombineAsEnglishSentence(),
				TitleStyling = _mediator.Send(new ConvertToTitleStylingTemplateData.Request(saleTract.Tract.Case)).Result,
				Description = saleTract.Tract.LegalDescription,
				MinimumBid = saleTract.MinimumBid == 0 ? "" : saleTract.MinimumBid.FormatAsDollarValue(),
				SitusAddress = _mediator.ToContactDetails(saleTract.Tract.SitusAddress).FormatUsingSeparator(", "),
				JudgmentThroughTaxYear = GetJudgmentThroughTaxYear(judgmentDate),
				PostJudgmentTaxYear = GetPostJudgmentTaxYear(judgmentDate)
			};
			if (!string.IsNullOrEmpty(saleTract.Tract.DeedReference))
			{
				tract.DeedReference = saleTract.Tract.DeedReference.Trim();
			}

			if (saleTract.Status == TractSaleStatus.Sold)
			{
				tract.PurchasePriceInDollar = saleTract.PurchasePrice == 0 ? "" : saleTract.PurchasePrice.FormatAsDollarValue();
				tract.Purchaser = saleTract.PurchaserName;
				tract.PurchaserAddress = _mediator.ToContactDetails(saleTract.PurchaserAddress).ToNonNull();
				tract.Sold = true;
				if (saleTract.IsReSale())
				{
					tract.IsReSale = true;
					tract.Grantor = saleTract.Tract.SaleTracts.First(x => x.Status == TractSaleStatus.BidInTrust).Trustee;
				}
			}
			if (saleTract.Status == TractSaleStatus.BidInTrust)
			{
				tract.Purchaser = saleTract.Trustee;
				tract.PurchaserAddress = _mediator.ToContactDetails(saleTract.PurchaserAddress).ToNonNull();
				tract.BidInTrust = true;
				var jurisdiction = TractPropertyAccountFilter.Active.GetFrom(saleTract.Tract).First().Jurisdiction;
				tract.MvbaContactOfficeAddress = _mediator.ToContactDetails(jurisdiction.SuitContactOffice?.MailingAddress).ToNonNull().ToLetterAddress();
			}
			if (saleTract.Status == TractSaleStatus.Withdrawn)
			{
				tract.IsWithdrawn = true;
			}
			return tract;
		}

		private static string GetJudgmentThroughTaxYear(DateTime? judgmentDate)
		{
			if (!judgmentDate.HasValue)
			{
				return "";
			}
			var date = judgmentDate.Value;
			return (date.Year - (date.Month == 1 ? 2 : 1)).ToString();
		}

		private static string GetPostJudgmentTaxYear(DateTime? judgmentDate)
		{
			if (!judgmentDate.HasValue)
			{
				return "";
			}
			var date = judgmentDate.Value;
			if (date.Month == 1)
			{
				return (date.Year - 1).ToString();
			}
			return date.Year.ToString();
		}

		protected override IList<ResaleTractModelForTemplates> Handle(Request request)
		{
			return ConvertResaleTracts(request.Tracts).ToList();
		}
	}
}