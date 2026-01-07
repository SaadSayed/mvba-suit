using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class NonMvbaClientTractMap : DomainEntityMap<NonMvbaClientTract>
	{
		public const int TaxYearMaxLength = 255;

		public NonMvbaClientTractMap()
		{
			Map(x => x.TaxYear).Length(TaxYearMaxLength);
			Map(x => x.TotalDue);
			Map(x => x.AmountNotProvided);
			Map(x => x.NoTaxesDue);
			References(x => x.Tract);
			References(x => x.Party);
		}
	}
}