using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCommonCoPlaintiffPetitionLanguage : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHaveCommonCoPlaintiffPetitionLanguage t, SelectedData selectedData)
		{
			var petitionLanguage = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet()
				.SelectMany(x => x.TractCoPlaintiffs)
				.Where(x => selectedData.DocumentType.AddCoPlaintiffs(x.CommonCoPlaintiff))
				.Select(x => x.CommonCoPlaintiff.PetitionLanguage)
				.Distinct()
				.ToList().Join(" ");
			t.PetitionLanguage = petitionLanguage;
			t.HasPetitionLanguage = !string.IsNullOrEmpty(petitionLanguage);
			t.HasMunicipalLienCoPlaintiffAmount = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet()
				.SelectMany(x => x.TractCoPlaintiffs)
				.Where(x => x.TractCoPlaintiffAmounts.Sum(y => y.CurrentTotalDue) > 0)
				.Any(x => selectedData.DocumentType.AddCoPlaintiffs(x.CommonCoPlaintiff));
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCommonCoPlaintiffPetitionLanguage;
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