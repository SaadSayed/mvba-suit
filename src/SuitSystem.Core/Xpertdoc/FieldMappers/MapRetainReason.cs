using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapRetainReason : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapRetainReason(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveRetainReason t, SelectedData selectedData)
		{
			var mvbaClients = selectedData.Case.Parties.Where(x => x.ClientType == ClientType.MvbaClient).ToList();
			var mvbaPartyNames = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(mvbaClients)).Result.Select(x => x.Name).ToList();
			var mvbaPlaintiffNames = selectedData.Case.Plaintiffs.Where(x => x.ClientType == ClientType.MvbaClient).Select(x => x.Name).ToList();
			var mvbaIntervenorNames = selectedData.Case.Intervenors.Where(x => x.ClientType == ClientType.MvbaClient).Select(x => x.Name).ToList();
			var partyNames = mvbaPartyNames.ChooseSingularOrPluralParty(mvbaPlaintiffNames, mvbaIntervenorNames);
			var defendants = selectedData.Case.Defendants.ChooseSingularOrPlural("defendant", "defendants");
			var hasHavePartyNames = mvbaPartyNames.ChooseSingularOrPlural("has", "have");
			var requestString = mvbaPartyNames.ChooseSingularOrPlural("requests", "request");

			t.RetainReason = RetainReason.GetFor(selectedData.Reason).OrDefault().GetMessage(partyNames, defendants, hasHavePartyNames, requestString);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveRetainReason;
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