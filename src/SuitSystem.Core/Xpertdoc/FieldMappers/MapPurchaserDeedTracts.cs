using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Converters;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapPurchaserDeedTracts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPurchaserDeedTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHavePurchaserDeedTracts t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var purchaserDeedTracts = _mediator.Send(new ConvertToSaleTractModelForTemplatesList.Request(_mediator.Send(new GetPurchaserDeedTracts.Request(templateData.Sale, selectedData.Tracts)).Result)).Result;
			t.PurchaserDeedTracts = purchaserDeedTracts;
			if (purchaserDeedTracts.Any())
			{
				t.HasPurchaserDeedTracts = true;
				purchaserDeedTracts.Last().AddPageBreak = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePurchaserDeedTracts;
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