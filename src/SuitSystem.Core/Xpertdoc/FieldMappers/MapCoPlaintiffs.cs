using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	public interface IMapCoPlaintiffs
	{
		void Map(IHaveCoPlaintiffs t, Case @case, DocumentType documentType);
	}

	[UsedImplicitly]
	public sealed class MapCoPlaintiffs : MediatR.NotificationHandler<MapTemplateDataRequest>, IMapCoPlaintiffs
	{
        private void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData.Case, selectedData.DocumentType);
		}

		public void Map(IHaveCoPlaintiffs t, Case @case, DocumentType documentType)
		{
			var coPlaintiffs = @case.CoPlaintiffs.Where(x => documentType.AddCoPlaintiffs(x.CoPlaintiff)).Select(x => x.Name).ToList();
			t.CoPlaintiffs = coPlaintiffs;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCoPlaintiffs;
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