using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSettingByTypeCountyCourtDateTime : IDomainQuery<Setting>
	{
		private readonly SettingType _settingType;
		private readonly County _county;
		private readonly SettingLocationType _locationType;
		private readonly CourtType _courtType;
		private readonly StateCourt _court;
		private readonly string _otherLocation;
		private readonly DateTime _judgmentDate;
		private readonly int? _judgmentTime;

		public GetSettingByTypeCountyCourtDateTime(SettingType settingType, County county, SettingLocationType locationType, CourtType courtType, StateCourt court, string otherLocation, DateTime judgmentDate, int? judgmentTime)
		{
			_settingType = settingType;
			_county = county;
			_locationType = locationType;
			_courtType = courtType;
			_court = court;
			_otherLocation = otherLocation;
			_judgmentDate = judgmentDate;
			_judgmentTime = judgmentTime;
		}

        public Expression<Func<Setting, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.SettingType == _settingType
                        && x.County == _county
                        && x.SettingLocationType == _locationType
                        && x.CourtType == _courtType
                        && x.Court == _court
                        && x.OtherLocation == _otherLocation
                        && x.SettingLocationType == _locationType
                        && x.SettingDate.Date == _judgmentDate.Date
                        && x.SettingTime == _judgmentTime;
        }
    }
}