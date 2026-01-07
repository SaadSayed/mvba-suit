using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapCoverLetterForPetitionDefendants : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapCoverLetterForPetitionDefendants(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveCoverLetterForPetitionDefendants t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var @case = selectedData.Case;
			var selectedDefendants = @case.ActiveDefendants
				.Where(x => x.Capacity == Capacity.PersonalLiability || x.Capacity == Capacity.NoPersonalLiability)
				.Where(x => x.HasMailingAddress || x.HasServiceAddress)
				.Where(x => x.ServiceType != ServiceType.CitationByPosting || x.ServiceType != ServiceType.CitationByPublication)
				.ToList()
                .Select(x =>
				{
					var defendant = _mediator.Send(new ConvertToLetterDefendantModelForTemplates.Request(x, templateData.SettingLocationType, templateData.TrialCourt, templateData.TrialCourtType, templateData.OtherLocation)).Result;
					defendant.Description = x.GetDescription().ToString();
					defendant.ControlNumber = @case.ControlNumber;
					return defendant;
				})
                .ToList();

			if (selectedDefendants.Any())
			{
				selectedDefendants.Last().AddPageBreak = false;
			}

			t.CoverLetterForPetitionDefendants = selectedDefendants;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveCoverLetterForPetitionDefendants;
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