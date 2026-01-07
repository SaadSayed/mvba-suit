using System;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Extensions;
using MvbaCore.Logging;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapParties : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[DebuggerStepThrough]
		public MapParties(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveParties t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (selectedData.Case is null)
			{
				var documents = templateData.DocumentTypes.Select(x => x.Description).ToList().CombineAsEnglishSentence();
				var message = $"Case is null when generating document - {documents}";
				Logger.Log(NotificationSeverity.Error, message);
				new ArgumentException(message).LogToElmah();
				return;
			}

			var suitType = selectedData.Case.SuitType.OrDefault();
			t.IsSuit = suitType == SuitType.Suit;
			t.PartyType = suitType.AttorneyFor;

			_mediator.Send(new SetTemplateDataPartyLists.Request(t, selectedData.Case)).Wait();
			_mediator.Send(new SetTemplateDataPlaintiffs.Request(t, selectedData.Case)).Wait();
			_mediator.Send(new SetTemplateDataIntervenors.Request(t, selectedData.Case)).Wait();

			var parties = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(selectedData.Case.Parties)).Result;

			t.IrsIsAParty = parties
				.Select(x => new[] { x.Name, x.CollectingFor })
				.SelectMany(x => x)
				.Concat(selectedData.Case.ActiveDefendants.Select(x => x.Name))
				.Where(x => !(x is null))
				.Any(x => x.IndexOf("Internal Revenue Service", StringComparison.InvariantCultureIgnoreCase) != -1);
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveParties;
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