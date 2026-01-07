using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSelectedDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapSelectedDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveSelectedDefendants t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (selectedData.Defendants is null)
			{
				return;
			}

			t.SelectedDefendantNames = selectedData.Defendants.Select(x => x.Name).ToList();
			t.SelectedDefendants = _mediator
				.Send(new ConvertToDefendantModelForTemplatesList.Request(
					selectedData.Defendants,
					selectedData.Case,
					selectedData,
					templateData.TaxYearToBeExcluded,
					selectedData.DocumentType.TaxRecordSource,
					selectedData.DocumentType,
					selectedData.Tracts)).Result;
			t.HasSelectedDefendants = selectedData.Defendants.Any();
			t.SelectedDefendantDescriptions = selectedData.Defendants
				.Select(x => x.GetDescription().ToString())
				.ToList();
			t.SelectedDefendantDescriptionsWithCapacity = selectedData.Defendants
				.Select(x => x.GetDescriptionWithCapacity().ToString())
				.ToList();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSelectedDefendants;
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