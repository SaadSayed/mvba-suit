using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapActiveDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapActiveDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveActiveDefendants t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var defendants = selectedData.DocumentType == DocumentType.CourtCostsJudgment || selectedData.DocumentType == DocumentType.WritOfExecution
				? selectedData.Case.ActiveDefendants.Where(x => x.Capacity == Capacity.PersonalLiability).ToList()
				: selectedData.Case.ActiveDefendants.ToList();
			t.ActiveDefendants = _mediator
				.Send(new ConvertToDefendantModelForTemplatesList.Request(defendants, selectedData.Case, selectedData, templateData.TaxYearToBeExcluded, selectedData.DocumentType.TaxRecordSource, selectedData.DocumentType, selectedData.Tracts)).Result;
			t.ActiveDefendantDescriptionsWithCapacity = defendants.Select(x => x.GetDescriptionWithCapacity().ToString()).ToList();
			t.ActiveDefendantNames = defendants.Select(x => x.Name).ToList();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveActiveDefendants;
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