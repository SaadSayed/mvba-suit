using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapAttorneys : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapAttorneys(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveAttorneys t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			templateData.AdLitemAttorney = _mediator.Send(new GetAdLitemAttorney.Request(selectedData.Case)).Result?.BarNumber;
			if (selectedData.DocumentType != DocumentType.StatementOfEvidence)
			{
				if (selectedData.DocumentType != DocumentType.CourtCostsJudgment)
				{
					templateData.NonMvbaClientAttorneys = _mediator.Send(new GetNonMvbaClientAttorneys.Request(selectedData.Case)).Result.Select(x => x.BarNumber).ToList();
				}

				templateData.DefendantAttorneys = _mediator.Send(new GetDefendantAttorneys.Request(selectedData.Case)).Result.Select(x => x.BarNumber).ToList();
			}

			var attorneys = selectedData.CaseAttorneyLookup.GetAllAttorneysInOrder();
			t.Attorneys = attorneys;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveAttorneys;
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