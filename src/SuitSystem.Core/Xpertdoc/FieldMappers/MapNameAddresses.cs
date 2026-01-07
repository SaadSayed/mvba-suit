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
	public sealed class MapNameAddresses : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapNameAddresses(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveNameAddress t, SelectedData selectedData)
		{
			var defendants = selectedData.DocumentType == DocumentType.CourtCostsJudgment
				? selectedData.Case.ActiveDefendants.Where(x => x.Capacity == Capacity.PersonalLiability).ToList()
				: selectedData.Case.ActiveDefendants.ToList();

			t.NameAddresses = _mediator.Send(new ConvertToNameAddressModelForTemplatesList.Request(
				defendants,
				selectedData.Case,
				selectedData,
				selectedData.DocumentType.TaxRecordSource,
				selectedData.DocumentType,
				selectedData.Tracts)).Result;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveNameAddress;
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