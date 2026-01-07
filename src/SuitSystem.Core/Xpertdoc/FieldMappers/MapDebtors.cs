using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Common.Xpertdoc.Model.Extensions;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapDebtors : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapDebtors(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveDebtors t, SelectedData selectedData)
		{
			var bankruptcyCase = selectedData.BankruptcyCase;
			var participants = bankruptcyCase.Debtors.Select(x => _mediator.Send(new ConvertToParticipantModelForTemplates.Request(x)).Result).ToList();
			t.Debtors = participants;
			t.DebtorNames = participants.Select(x => x.Name).ToList().CombineAsEnglishSentence();
			t.DebtorAddresses = participants.Select(x => x.Address.FormatUsingSeparator(", ")).Distinct().ToList().CombineAsEnglishSentence();
			var debtorOtherNames = bankruptcyCase.Debtors
				.SelectMany(x => x.OtherNames)
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.NameType.Description + " " + x.Name);
			var debtorOtherBusinessNames = bankruptcyCase.OtherBusinessNames
				.OrderBy(x => x.DisplayOrderNumber)
				.Select(x => x.NameType.Description + " " + x.Name);
			t.DebtorOtherNames = debtorOtherNames.Concat(debtorOtherBusinessNames).ToList().Join(", ");
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveDebtors;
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