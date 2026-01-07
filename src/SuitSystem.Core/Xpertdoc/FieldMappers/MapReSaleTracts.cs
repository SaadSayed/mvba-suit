using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapResaleTracts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapResaleTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveResaleTracts t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var tractToResaleTractLookup = templateData.Sale.Tracts.Where(x => x.IsReSale()).ToDictionary(x => x.Tract.Id, x => x);
			var resaleTracts = selectedData.Tracts.Where(tract => tractToResaleTractLookup.ContainsKey(tract.Id)).Select(tract => tractToResaleTractLookup[tract.Id]).ToList();
			t.HasReSaleTracts = resaleTracts.Any();
			foreach (var resaleTract in resaleTracts)
			{
				var saleCaseDisplayOrderNumber = resaleTract.Tract.Case.SaleCases.FirstOrDefault(x => x.Sale == templateData.Sale)?.DisplayOrderNumber ?? 0;
				resaleTract.DisplayOrderNumber = saleCaseDisplayOrderNumber * 100 + resaleTract.Tract.DisplayOrderNumber;
			}

			t.ReSaleTracts = _mediator.Send(new ConvertToResaleTractModelForTemplatesList.Request(resaleTracts)).Result;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveResaleTracts;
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