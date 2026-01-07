using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSaleTracts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapSaleTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveSaleTracts t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var tractToSaleTractLookup = templateData.Sale.Tracts.Where(x => !x.IsReSale()).ToDictionary(x => x.Tract.Id, x => x);
			var saleTracts = selectedData.Tracts.Where(tract => tractToSaleTractLookup.ContainsKey(tract.Id)).Select(tract => tractToSaleTractLookup[tract.Id]).ToList();
			t.HasSaleTracts = saleTracts.Any();
			foreach (var saleTract in saleTracts)
			{
				var saleCaseDisplayOrderNumber = saleTract.Tract.Case.SaleCases.FirstOrDefault(x => x.Sale == templateData.Sale)?.DisplayOrderNumber ?? 0;
				saleTract.DisplayOrderNumber = saleCaseDisplayOrderNumber * 100 + saleTract.Tract.DisplayOrderNumber;
			}

			t.SaleTracts = _mediator.Send(new ConvertToSaleTractModelForTemplatesList.Request(saleTracts)).Result;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleTracts;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData, notification.SelectedData);
		}
	}
}