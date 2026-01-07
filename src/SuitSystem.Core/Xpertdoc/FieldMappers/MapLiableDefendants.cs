using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapLiableDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapLiableDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveLiableDefendants t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var defendants = _mediator
				.Send(new ConvertToDefendantModelForTemplatesList.Request(selectedData.Case.ActiveDefendants,
					selectedData.Case,
					selectedData,
					templateData.TaxYearToBeExcluded,
					selectedData.DocumentType.TaxRecordSource,
					selectedData.DocumentType,
					selectedData.Tracts)).Result;
			t.LiableDefendants = defendants.Where(x => x.HasPersonalLiability).ToList();
			t.HasNonLiableDefendants = defendants.Any(x => !x.HasPersonalLiability);
			t.NonLiableDefendants = defendants.Where(x => !x.HasPersonalLiability).ToList();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveLiableDefendants;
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