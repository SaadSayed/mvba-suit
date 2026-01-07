using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapBankruptcyCaseInfo : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic ta, SelectedData selectedData)
		{
			Map(ta, selectedData);
		}

		private static void Map(IHaveBankruptcyCaseInfo t, SelectedData selectedData)
		{
			var bankruptcyCase = selectedData.BankruptcyCase;
			t.CaseNumber = bankruptcyCase.CaseNumber;
			t.District = bankruptcyCase.Court.District;
			t.Division = bankruptcyCase.Court.Division;
			t.State = bankruptcyCase.Court.State.Description;
			t.CourtDescription = bankruptcyCase.Court.GetDescription();
			t.ChapterType = bankruptcyCase.ChapterType.Description;
			t.CaseStatus = bankruptcyCase.Status.Description;
			t.CaseStatusDate = bankruptcyCase.StatusDate;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveBankruptcyCaseInfo;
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