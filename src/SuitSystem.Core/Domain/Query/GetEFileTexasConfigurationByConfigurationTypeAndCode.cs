using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetEFileTexasConfigurationByConfigurationTypeAndCode : IDomainQuery<EFileTexasConfiguration>
	{
		private readonly EFileTexasConfigurationType _configurationType;
		private readonly string _code;

		public GetEFileTexasConfigurationByConfigurationTypeAndCode(EFileTexasConfigurationType configurationType, string code)
		{
			_configurationType = configurationType;
			_code = code;
		}

        public Expression<Func<EFileTexasConfiguration, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.ConfigurationType == _configurationType && x.Code == _code;
        }
    }
}