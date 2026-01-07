using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCivilCaseInfoSheetData : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapCivilCaseInfoSheetData(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private void Map(IHaveCivilCaseInfoSheetData t, SelectedData selectedData)
		{
			t.ActiveDefendantNamesPageTwo = selectedData.Case.ActiveDefendants.Select(x => x.Name).ToList();
			if (t.ActiveDefendantNamesPageTwo.Count > 3)
			{
				t.NeedSecondPageOfDefendants = true;
				// remove first 3 names
				t.ActiveDefendantNamesPageTwo.RemoveAt(0);
				t.ActiveDefendantNamesPageTwo.RemoveAt(0);
				t.ActiveDefendantNamesPageTwo.RemoveAt(0);
			}
			else
			{
				t.NeedSecondPageOfDefendants = false;
				t.ActiveDefendantNamesPageTwo.Clear();
			}

			var parties = _mediator.Send(new ConvertToPartyModelForTemplatesList.Request(selectedData.Case.Parties)).Result;
			var plaintiffs = parties.Where(x => x.IsPlaintiff).ToList();
			t.PlaintiffNamesPageTwo = plaintiffs.Select(x => x.Name).ToList();

			if (t.PlaintiffNamesPageTwo.Count > 2)
			{
				t.NeedSecondPageOfPlaintiffs = true;
				// remove first 2 names
				t.PlaintiffNamesPageTwo.RemoveAt(0);
				t.PlaintiffNamesPageTwo.RemoveAt(0);
			}
			else
			{
				t.NeedSecondPageOfPlaintiffs = false;
				t.PlaintiffNamesPageTwo.Clear();
			}

			t.CheckPart4Checkbox = selectedData.Case.FilingCounty is null || selectedData.Case.FilingCounty.Name != "Bell";
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCivilCaseInfoSheetData;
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