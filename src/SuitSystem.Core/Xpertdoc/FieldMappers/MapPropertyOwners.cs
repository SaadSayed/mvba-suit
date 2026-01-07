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
	public sealed class MapPropertyOwners : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPropertyOwners(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHavePropertyOwners t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var propertyOwners = _mediator.Send(new ConvertPropertyOwnerToDefendantModelForTemplatesList.Request(
				selectedData.Case.ActiveDefendants,
				selectedData.Case,
				selectedData,
				templateData.TaxYearToBeExcluded,
				selectedData.DocumentType.TaxRecordSource,
				selectedData.DocumentType,
				selectedData.Tracts)).Result;
			t.PropertyOwners = propertyOwners;
			t.PropertyOwnersDescriptionsWithCapacity = selectedData.Case.ActiveDefendants
				.Where(x => x.Capacity == Capacity.NoPersonalLiability || x.Capacity == Capacity.PersonalLiability)
				.Select(x => x.GetDefendantAndDescriptionForTaxWarrantDocuments())
				.ToList();
			t.PropertyOwnersNames = selectedData.Case.ActiveDefendants
				.Where(x => x.Capacity == Capacity.NoPersonalLiability || x.Capacity == Capacity.PersonalLiability)
				.Select(x => x.Name)
				.ToList();
			t.HasPropertyOwners = propertyOwners.Any();
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePropertyOwners;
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