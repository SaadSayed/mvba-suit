using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetEFileTexasConfigurationByCountyAndStateCourtAndConfigurationType : IDomainQuery<EFileTexasConfiguration>
	{
		private readonly County _county;
		private readonly StateCourt _stateCourt;
		private readonly EFileTexasConfigurationType _configurationType;

		public GetEFileTexasConfigurationByCountyAndStateCourtAndConfigurationType(County county, StateCourt stateCourt, EFileTexasConfigurationType configurationType)
		{
			_county = county;
			_stateCourt = stateCourt;
			_configurationType = configurationType;
		}

        public Expression<Func<EFileTexasConfiguration, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.County == _county && x.StateCourt == _stateCourt && x.ConfigurationType == _configurationType;
        }
    }
}