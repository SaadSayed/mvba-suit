using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSelectedTracts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapSelectedTracts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveSelectedTracts t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (selectedData.Tracts is null)
			{
				return;
			}

			t.HasSelectedTracts = selectedData.Tracts.Any();
			var includeTractsWithZeroAmounts = IncludeTractsWithZeroAmounts(templateData);
			t.SelectedTracts = _mediator.Send(new ConvertToTractModelForTemplatesListOrderedByTractNumber.Request(selectedData.Tracts,
				templateData.TaxYearToBeExcluded,
				includeTractsWithZeroAmounts,
				selectedData.DocumentType.TaxRecordSource,
				selectedData.DocumentType)).Result;
		}

		private static bool IncludeTractsWithZeroAmounts(TemplateData.TemplateData templateData)
		{
			var includeTractsWithZeroAmounts =
				templateData.DocumentTypes.Any(x => x == DocumentType.PartialDismissal || x == DocumentType.MotionForPartialDismissal || x == DocumentType.OrderOfPartialDismissal || x == DocumentType.PartialReleaseOfJudgment || x == DocumentType.ReleaseOfLisPendens);
			return includeTractsWithZeroAmounts;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSelectedTracts;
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