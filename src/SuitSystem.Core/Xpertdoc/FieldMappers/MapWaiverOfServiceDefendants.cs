using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapWaiverOfServiceDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapWaiverOfServiceDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveWaiverOfServiceDefendants t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var selectedDefendants = selectedData.DefendantsForWaiverOfService
                .Select(x =>
			    {
				    var defendant = _mediator.Send(new ConvertToLetterDefendantModelForTemplates.Request(x, templateData.SettingLocationType, templateData.TrialCourt, templateData.TrialCourtType, templateData.OtherLocation)).Result;
				    defendant.WaiverOfServiceName = x.GetWaiverOfServiceName();
				    defendant.WaiverOfServiceNameWithLanguage = x.GetWaiverOfServiceNameWithLanguage();
				    defendant.WaiverOfServicePartyTypeDescription = x.GetWaiverOfServicePartyDescription();
				    defendant.HasWaiverOfServicePartyTypeDescription = !string.IsNullOrEmpty(defendant.WaiverOfServicePartyTypeDescription);
				    return defendant;
			    })
                .ToList();

			if (selectedDefendants.Any())
			{
				selectedDefendants.Last().AddPageBreak = false;
			}

			t.WaiverOfServiceDefendants = selectedDefendants;
			t.HasWaiverOfServiceDefendants = selectedDefendants.Any();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveWaiverOfServiceDefendants;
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