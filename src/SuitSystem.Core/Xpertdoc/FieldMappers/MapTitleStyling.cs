using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapTitleStyling : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapTitleStyling(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveTitleStyling t, SelectedData selectedData)
		{
			t.TitleStylingTemplateData = _mediator.Send(new ConvertToTitleStylingTemplateData.Request(selectedData.Case)).Result;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveTitleStyling;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}