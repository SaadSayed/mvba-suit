using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSaleReturnDate : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapSaleReturnDate(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData)
		{
			Map(t, templateData);
		}

		private void Map(IHaveSaleReturnDate t, TemplateData.TemplateData templateData)
		{
			var month = templateData.Sale.ReturnMonth.HasValue ? _mediator.Send(new GetMonth.Request(templateData.Sale.ReturnMonth.Value)).Result.MonthName : null;
			t.ReturnDate = ThreePartDateFormats.GetDate(templateData.Sale.ReturnDay, month, templateData.Sale.ReturnYear);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSaleReturnDate;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.TemplateData);
		}
	}
}