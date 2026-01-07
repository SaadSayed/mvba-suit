using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	[UsedImplicitly]
	public class GetSettingByCountyAndDate : IDomainQuery<Setting>
	{
		private readonly County _county;
		private readonly int? _month;
		private readonly int? _year;

		public GetSettingByCountyAndDate(County county, int? year, int? month)
		{
			_county = county;
			_year = year;
			_month = month;
		}

        public Expression<Func<Setting, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => (_county == null || x.County == _county) && // *** do not replace == with is here
                        (_year == null || x.SettingDate.Year == _year) && // *** do not replace == with is here
                        (_month == null || x.SettingDate.Month == _month); // *** do not replace == with is here
        }
    }
}