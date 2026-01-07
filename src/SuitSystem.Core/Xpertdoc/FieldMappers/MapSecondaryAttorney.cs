using JetBrains.Annotations;

using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapSecondaryAttorney : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
        private static void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private static void Map(IHaveSecondaryAttorney t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var hasSecondaryAttorney = templateData.SecondaryAttorney?.Id > 0 && templateData.SecondaryAttorney.Id != templateData.SigningAttorney?.Id;
			if (hasSecondaryAttorney)
			{
				var attorney = selectedData.CaseAttorneyLookup.Get(templateData.SecondaryAttorney); // _mediator.Send(new ConvertToAttorneyModelForTemplates.Request(templateData.SecondaryAttorney, selectedData.Case, selectedData.DocumentType)).Result;
				t.SecondaryAttorney = attorney;
			}

			t.HasSecondaryAttorney = hasSecondaryAttorney;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveSecondaryAttorney;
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