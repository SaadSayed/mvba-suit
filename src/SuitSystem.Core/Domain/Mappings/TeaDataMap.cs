using JetBrains.Annotations;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class TeaDataMap : DomainEntityMap<TeaData>
	{
		public const int TypeMaxLength = 255;
		protected TeaDataMap()
		{
			Map(x => x.Amount);
			Map(x => x.FiscalYearEndingDate);
			Map(x => x.SchoolDistrict_Id);
			Map(x => x.Type).Length(TypeMaxLength);
			Map(x => x.Year);
		}
	}
}