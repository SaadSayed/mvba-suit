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
	public sealed class MapPurchasers : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapPurchasers(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHavePurchasers t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var purchasers = _mediator.Send(new ConvertPurchasersToDefendantModelForTemplatesList.Request(
				selectedData.Case.ActiveDefendants,
				selectedData.Case,
				selectedData,
				templateData.TaxYearToBeExcluded,
				selectedData.DocumentType.TaxRecordSource,
				selectedData.DocumentType,
				selectedData.Tracts)).Result;
			t.Purchasers = purchasers;
			t.PurchasersDescriptionsWithCapacity = selectedData.Case.ActiveDefendants.Where(x => x.Capacity == Capacity.Purchaser).Select(x => x.GetDefendantAndDescriptionForTaxWarrantDocuments()).ToList();
			t.PurchasersNames = selectedData.Case.ActiveDefendants.Where(x => x.Capacity == Capacity.Purchaser).Select(x => x.Name).ToList();
			t.HasPurchaser = purchasers.Any();
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePurchasers;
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