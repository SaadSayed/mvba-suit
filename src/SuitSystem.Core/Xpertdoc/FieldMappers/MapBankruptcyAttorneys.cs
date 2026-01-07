using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapBankruptcyAttorneys : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapBankruptcyAttorneys(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveBankruptcyAttorneys t, SelectedData selectedData)
		{
			t.Attorneys = _mediator.Send(new ConvertToBankruptcyAttorneyModelForTemplatesList.Request(selectedData.BankruptcyCase)).Result;
			t.HasDebtorAttorney = true;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveBankruptcyAttorneys;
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