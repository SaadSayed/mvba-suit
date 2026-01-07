using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Model;

using Case = SuitSystem.Core.Domain.Case;
using SaleTract = SuitSystem.Core.Domain.SaleTract;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToSaleCaseModelForTemplates : RequestHandler<ConvertToSaleCaseModelForTemplates.Request, SaleCaseModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToSaleCaseModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<SaleCaseModelForTemplates>
		{
			[NotNull]
			public Case Case { get; }
			[NotNull]
			public List<SaleTract> SaleTracts { get; }

			public Request([NotNull] Case @case, [NotNull] List<SaleTract> saleTracts)
			{
				Case = @case;
				SaleTracts = saleTracts;
			}
		}

		private SaleCaseModelForTemplates Convert(Case @case, IReadOnlyCollection<SaleTract> saleTracts)
		{
			var saleCase = new SaleCaseModelForTemplates
				               {
					               TitleStylingTemplateData = _mediator.Send(new ConvertToTitleStylingTemplateData.Request(@case)).Result,
					               SaleTracts = saleTracts.Select(x => _mediator.Send(new ConvertToSaleTractModelForTemplates.Request(x)).Result).ToList(),
					               CauseNumber = @case.GetCaseNumber()
				               };
			saleCase.ShowDisbursementDetails = saleCase.SaleTracts.Any(x => x.Sold);
			saleTracts.Where(x => x.Status == TractSaleStatus.Sold)
			          .ForEach(x => saleCase.SoldPropertyAccounts.AddRange(_mediator.Send(new ConvertToSoldPropertyAccountModelForTemplatesList.Request(x)).Result));
			saleCase.TotalPurchasePrice = saleCase.SaleTracts.Sum(x => x.PurchasePrice).FormatAsDollarValue();
			return saleCase;
		}

		protected override SaleCaseModelForTemplates Handle(Request request)
		{
			return Convert(request.Case, request.SaleTracts);
		}
	}
}