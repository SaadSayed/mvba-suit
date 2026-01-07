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
	public sealed class MapCountyClerk : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapCountyClerk(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveCountyClerk t, SelectedData selectedData)
		{
			var filingCounty = selectedData.Case.FilingCounty;
			var countyClerk = filingCounty?.Clerks.FirstOrDefault(x => x.ClerkType == ClerkType.DistrictClerk);
			t.ClerkName = countyClerk?.Name;
			t.ClerkContactDetails = _mediator.Send(new ConvertToContactDetails.Request(countyClerk?.Address, countyClerk?.Phone, countyClerk?.Fax)).Result;
			t.ClerkHandlesCiteByPost = filingCounty?.ClerkHandlesCiteByPost ?? false;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCountyClerk;
		}

		protected override void Handle(MapTemplateDataRequest notification)
		{
			if (!IsMatch(notification.Target))
			{
				return;
			}

			MapTo(notification.Target, notification.SelectedData);
		}
	}
}