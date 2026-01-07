using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Xpertdoc.Converters;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapTaxDue : MediatR.NotificationHandler<MapTemplateDataRequest>
	{
		private readonly ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter _tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter;

		[System.Diagnostics.DebuggerStepThrough]
		public MapTaxDue(
			ITractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter)
		{
			_tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter = tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter;
		}

		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveTaxDue t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var requestedTracts = selectedData.DocumentType.TractSource.GetTracts(selectedData.Tracts, selectedData.Case).ToHashSet().ToList();
			t.TotalBaseTaxDue = TotalBaseTaxGenerator.GetTotalBaseTax(requestedTracts,
				templateData.TaxYearToBeExcluded,
				selectedData.DocumentType.TaxRecordSource);
			var subjurisdictionTotalSummaries = _tractToPlaintiffPlaintiffTaxRecordSummaryModelForTemplatesConverter.Convert(requestedTracts,
				selectedData.DocumentType.TaxRecordSource,
				templateData.TaxYearToBeExcluded,
				selectedData.DocumentType);
			t.TotalTaxDue = subjurisdictionTotalSummaries.Sum(x => x.TotalAmountDue)?.RoundUpToNearestPenny() ?? 0;
			t.TotalTaxDueNext = subjurisdictionTotalSummaries.Sum(x => x.TotalNextAmountDue)?.RoundUpToNearestPenny() ?? 0;
			t.TotalTaxDueThirdMonth = subjurisdictionTotalSummaries.Sum(x => x.TotalThirdMonthAmountDue).RoundUpToNearestPenny();
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveTaxDue;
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