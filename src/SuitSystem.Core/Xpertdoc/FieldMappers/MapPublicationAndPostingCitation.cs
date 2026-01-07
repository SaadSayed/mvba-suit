using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapPublicationAndPostingCitation : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, selectedData);
		}

		private static void Map(IHavePublicationAndPostingCitation t, SelectedData selectedData)
		{
			var defendants = selectedData.Case.ActiveDefendants
				.Where(x => x.ServiceType == ServiceType.CitationByPublication || x.ServiceType == ServiceType.CitationByPosting)
				.ToList();

			if (!defendants.Any())
			{
				return;
			}

			var defendant = defendants.First();

			if (defendant.ServiceType == ServiceType.CitationByPublication)
			{
				var citation = defendant.CitationHistory
					.OrderByDescending(x => x.CitationDate)
					.FirstOrDefault(x => x.ServiceType == ServiceType.CitationByPublication);

				t.NewspaperName = citation?.Newspaper?.Name;
				t.FirstPublicationDate = citation?.FirstPublicationDate.DisplayAs_September_23_1976() ?? "";
				t.SecondPublicationDate = citation?.SecondPublicationDate.DisplayAs_September_23_1976() ?? "";
			}

			t.IsCitationByPublication = defendant.ServiceType == ServiceType.CitationByPublication;
			t.IsCitationByPosting = defendant.ServiceType == ServiceType.CitationByPosting;
			t.CitationType = defendant.ServiceType.GetCitationType();
		}

		private static bool IsMatch(object target)
		{
			return target is IHavePublicationAndPostingCitation;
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