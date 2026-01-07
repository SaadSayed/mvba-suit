using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSaleCases : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapSaleCases(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveSaleCases t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var tractToSaleTractLookup = templateData.Sale.Tracts.Where(x => !x.IsReSale()).ToDictionary(x => x.Tract.Id, x => x);
			var saleTracts = selectedData.Tracts.Where(tract => tractToSaleTractLookup.ContainsKey(tract.Id)).Select(tract => tractToSaleTractLookup[tract.Id]).ToList();
			foreach (var saleTract in saleTracts)
			{
				var saleCaseDisplayOrderNumber = saleTract.Tract.Case.SaleCases.FirstOrDefault(x => x.Sale == templateData.Sale)?.DisplayOrderNumber ?? 0;
				saleTract.DisplayOrderNumber = saleCaseDisplayOrderNumber * 100 + saleTract.Tract.DisplayOrderNumber;
			}

			var saleCases = saleTracts.OrderBy(x => x.DisplayOrderNumber).Select(x => x.Tract.Case).Distinct().Select(x => _mediator.Send(new ConvertToSaleCaseModelForTemplates.Request(x, templateData.Sale.Tracts.Where(saleTract => saleTract.Tract.Case == x && !saleTract.IsReSale()).ToList())).Result).ToList();
			t.SaleCases = saleCases;
			if (saleCases.Any())
			{
				saleCases.Last().AddPageBreak = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleCases;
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