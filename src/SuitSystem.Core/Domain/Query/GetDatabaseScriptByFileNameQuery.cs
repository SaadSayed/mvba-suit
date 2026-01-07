using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetDatabaseScriptByFileNameQuery : IDomainQuery<DatabaseScript>
	{
		public GetDatabaseScriptByFileNameQuery(string fileName)
		{
			FileName = fileName;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public string FileName { get; }

        public Expression<Func<DatabaseScript, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.FileName == FileName;
        }
    }
}