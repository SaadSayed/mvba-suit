using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapDateFiledWithFormat_February_9_2012 : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveDateFiledWithFormat_February_9_2012 t, SelectedData selectedData)
		{
			if (!(selectedData.BankruptcyCase?.DateFiled is null))
			{
				t.DateFiled = selectedData.BankruptcyCase.DateFiled.DisplayAs_September_23_1976();
				t.YearFiled = selectedData.BankruptcyCase.DateFiled.GetYear();
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveDateFiledWithFormat_February_9_2012;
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