using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	public static class TotalBaseTaxGenerator
	{
		private static decimal GetCurrentOverallTotalBaseDue(Tract tract, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource)
		{
			return TractPropertyAccountFilter.Active.GetFrom(tract)
				.Sum(propertyAccount => GetCurrentOverallTotalBaseDue(propertyAccount, taxYearToBeExcluded, taxRecordSource));
		}

		private static decimal GetCurrentOverallTotalBaseDue(TractPropertyAccount propertyAccount, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource)
		{
			var taxRecords = taxRecordSource.GetTaxRecords(propertyAccount)
				.Where(x => x.TaxYear != (taxYearToBeExcluded ?? 0))
				.ToList();
			var currentOverallTotalDue = GetCurrentOverallTotalBaseDue(taxRecords);
			return currentOverallTotalDue;
		}

		private static decimal GetCurrentOverallTotalBaseDue([CanBeNull] IList<IConvertibleToTaxRecordDto> taxRecords)
		{
			if (taxRecords is null || taxRecords.Count == 0)
			{
				return 0;
			}
			// ReSharper disable once AssignNullToNotNullAttribute
			return taxRecords
				.Where(tr => tr.Subjurisdiction?.ContractStatus.IsActive == true)
				.Sum(tr => tr.BaseTax);
		}

		public static decimal GetTotalBaseTax(IEnumerable<Tract> tracts, int? taxYearToBeExcluded, TaxRecordSource taxRecordSource)
		{
			return tracts.Sum(tract => GetCurrentOverallTotalBaseDue(tract, taxYearToBeExcluded, taxRecordSource));
		}
	}
}