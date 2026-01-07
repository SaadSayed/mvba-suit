using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Xpertdoc.FieldMappers.FieldMapInterfaces;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Xpertdoc.FieldMappers
{
	[UsedImplicitly]
	public sealed class MapMobileHomeLien : NotificationHandler<MapTemplateDataRequest>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public MapMobileHomeLien(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		public void MapTo(dynamic t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			Map(t, templateData, selectedData);
		}

		private void Map(IHaveMobileHomeLien t, TemplateData.TemplateData templateData, SelectedData selectedData)
		{
			var hasMobileHomeLien = selectedData.Case.ActiveTracts.Any(x => !(x.MobileHomeLienType is null));
			if (hasMobileHomeLien)
			{
				var mobileHomeTaxes = selectedData.Case.ActiveTracts
					.SelectMany(x => x.TractPropertyAccounts)
					.Where(x => !x.Inactive)
					.SelectMany(x => x.TractTaxRecords)
					.Where(x => x.IsMobileHome)
					.ToList();
				t.HasMobileHomeLien = mobileHomeTaxes.Any();
				if (mobileHomeTaxes.Any())
				{
					var years = mobileHomeTaxes
						.Select(x => x.TaxYear)
						.Distinct()
						.OrderBy(x => x)
						.Select(x => x.ToString())
						.ToArray();
					t.MobileHomeYearsDue = years.CombineAsEnglishSentence();
					var calculationDate = _mediator.Send(new GetTaxCalculationDate.Request(templateData)).Result;
					var calculatedTaxRecordModels = mobileHomeTaxes.Select(x => _mediator.Send(new CalculateTaxes.Request(x, true, calculationDate, selectedData.Case.JudgmentDate)).Result).ToList();

					t.MobileHomeTotalDue = calculatedTaxRecordModels.Sum(y => y.TotalDue);
				}
			}
		}

		private static bool IsMatch(object target)
		{
			return target is IHaveMobileHomeLien;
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