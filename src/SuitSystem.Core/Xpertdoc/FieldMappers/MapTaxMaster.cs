using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapTaxMaster : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapTaxMaster(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveTaxMaster t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			t.TaxMasterTemplateData = _mediator.Send(new ConvertToTaxMasterTemplateData.Request(templateData, selectedData.Case)).Result;
			t.HasTaxMaster = !string.IsNullOrEmpty(selectedData.Case.FilingCounty?.TaxMasterName);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveTaxMaster;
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