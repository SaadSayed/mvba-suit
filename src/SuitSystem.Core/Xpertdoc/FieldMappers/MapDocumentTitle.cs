using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapDocumentTitle : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveDocumentTitle t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (selectedData.DocumentType == DocumentType.Petition || selectedData.DocumentType == DocumentType.PleaOfIntervention)
			{
				t.DocumentTitle = GetTitle(selectedData.DocumentType,
					selectedData.DocumentType == DocumentType.Petition
						? templateData.PetitionAmendNumber
						: selectedData.DocumentType == DocumentType.PleaOfIntervention
							? templateData.InterventionAmendNumber
							: 0);
			}
		}

		public static string GetTitle(DocumentType documentType, int amendNumber)
		{
			if (documentType != DocumentType.Petition && documentType != DocumentType.PleaOfIntervention)
			{
				throw new TemplateGenerationException("Title can be generated only for Petition and Plea Of Intervention");
			}
			if (amendNumber == 0)
			{
				return documentType == DocumentType.Petition ? $"Original {documentType.Description}" : documentType.Description;
			}
			return $"{amendNumber.ToOrdinalText()} Amended {documentType.Description}".Trim();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveDocumentTitle;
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