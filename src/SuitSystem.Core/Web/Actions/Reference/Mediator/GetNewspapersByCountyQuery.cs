using System;
using System.Diagnostics;
using System.Linq.Expressions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
	public class GetNewspapersByCountyQuery : IDomainQuery<Newspaper>
	{
		private readonly County _county;

        [DebuggerStepThrough]
		public GetNewspapersByCountyQuery(County county)
		{
			_county = county;
		}

        public Expression<Func<Newspaper, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.County == _county;
        }
    }
}