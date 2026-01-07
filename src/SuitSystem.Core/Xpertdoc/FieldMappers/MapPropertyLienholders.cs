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
	public sealed class MapPropertyLienholders : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPropertyLienholders(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHavePropertyLienholders t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var propertyLienholders = _mediator
				.Send(new ConvertLienholdersToDefendantModelForTemplatesList.Request(
					selectedData.Case.ActiveDefendants,
					selectedData.Case,
					selectedData,
					templateData.TaxYearToBeExcluded,
					selectedData.DocumentType.TaxRecordSource,
					selectedData.DocumentType,
					selectedData.Tracts)).Result;
			t.PropertyLienholders = propertyLienholders;
			t.PropertyLienholdersDescriptionsWithCapacity = selectedData.Case.ActiveDefendants.Where(x => x.Capacity == Capacity.Lienholder || x.Capacity == Capacity.JudgmentLienholder)
				.Select(x => x.GetDefendantAndDescriptionForTaxWarrantDocuments()).ToList();
			t.PropertyLienholdersNames = selectedData.Case.ActiveDefendants.Where(x => x.Capacity == Capacity.Lienholder || x.Capacity == Capacity.JudgmentLienholder)
				.Select(x => x.Name).ToList();
			t.HasPropertyLienholders = propertyLienholders.Any();
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePropertyLienholders;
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