using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapRequestForDisclosureItem : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapRequestForDisclosureItem(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveRequestForDisclosureItems t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			t.RequestForDisclosureItems = _mediator.Send(new ConvertToRequestForDisclosureModelForTemplatesList.Request(selectedData.CaseAttorneys, selectedData.Defendants, templateData.TaxCalculationMonth, templateData.TaxCalculationYear, selectedData.DocumentType, selectedData.Tracts, selectedData, templateData.SigningAttorney, templateData.SecondaryAttorney, templateData.IncludeSignature, templateData.DefendantAttorneys, templateData.DocumentSelectionType)).Result;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveRequestForDisclosureItems;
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