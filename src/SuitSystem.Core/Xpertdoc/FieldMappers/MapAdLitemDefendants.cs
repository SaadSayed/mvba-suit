using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAdLitemDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapAdLitemDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveAdLitemDefendants t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var convertedDefendants = _mediator
				.Send(new ConvertToDefendantModelForTemplatesList.Request(selectedData.Case.ActiveDefendants,
					selectedData.Case,
					selectedData,
					templateData.TaxYearToBeExcluded,
					selectedData.DocumentType.TaxRecordSource,
					selectedData.DocumentType,
					selectedData.Tracts)).Result;
			t.AdLitemDefendants = convertedDefendants
				.Where(x => x.IsBeingServedByPosting || x.IsBeingServedByPublication)
				.ToList();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveAdLitemDefendants;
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