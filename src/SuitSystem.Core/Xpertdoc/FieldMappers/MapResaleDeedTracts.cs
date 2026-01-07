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
	public sealed class MapResaleDeedTracts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapResaleDeedTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveResaleDeedTracts t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var resaleDeedTracts = _mediator.Send(new ConvertToSaleTractModelForTemplatesList.Request(_mediator.Send(new GetReSaleDeedTracts.Request(templateData.Sale, selectedData.Tracts)).Result)).Result;
			t.ReSaleDeedTracts = resaleDeedTracts;
			if (resaleDeedTracts.Any())
			{
				t.HasReSaleDeedTracts = true;
				resaleDeedTracts.Last().AddPageBreak = false;
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveResaleDeedTracts;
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