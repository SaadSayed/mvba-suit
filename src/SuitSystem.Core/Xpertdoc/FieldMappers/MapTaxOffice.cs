using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapTaxOffice : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapTaxOffice(
			IMediator mediator)
		{
			_mediator = mediator;
		}

        private void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveTaxOffices t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			if (selectedData.Tracts is null)
			{
				return;
			}

			var requestedDefendants = (selectedData.DocumentType.DefendantSource.GetDefendants(selectedData.Defendants, selectedData.Case) ?? new List<Defendant>()).ToHashSet();
			var requestedTracts = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToList();
			t.TaxOffices = _mediator.Send(new ConvertToTaxOfficeModelForTemplatesList.Request(
				requestedTracts,
				templateData.CreateTaxStatement,
				templateData.TaxYearToBeExcluded,
				selectedData.DocumentType.TaxRecordSource,
				requestedDefendants,
				templateData.SubjectPremises,
				selectedData.DocumentType,
				selectedData.Tracts,
				selectedData)).Result;
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveTaxOffices;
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