using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCourtCosts : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapCourtCosts(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveCourtCosts t, SelectedData selectedData)
		{
			var courtCosts = _mediator.Send(new SumCaseFees.Request(selectedData.Case.CaseFees, SuitCaseFeeType.CourtCosts)).Result;
			var titleResearchExpense = _mediator.Send(new SumCaseFees.Request(selectedData.Case.CaseFees, SuitCaseFeeType.TitleResearchFee)).Result;

			t.CourtCosts = selectedData.Case.CaseFees.Any(x => x.Type == SuitCaseFeeType.CourtCosts)
				? courtCosts.FormatAsDollarValue()
				: courtCosts > 0
					? courtCosts.FormatAsDollarValue()
					: "";
			t.HasCourtCosts = courtCosts > 0 || selectedData.Case.CaseFees.Any(x => x.Type == SuitCaseFeeType.CourtCosts);
			t.CourtCostsWithTitleResearchExpenses = (courtCosts + titleResearchExpense).FormatAsDollarValue();
			t.TitleResearchExpenses = titleResearchExpense.FormatAsDollarValue();
			t.HasTitleResearchExpenses = titleResearchExpense > 0;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCourtCosts;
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