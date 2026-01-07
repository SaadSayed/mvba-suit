using System;
using System.Linq.Expressions;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetObjectByKey<T> : IDomainQuery<T>
		where T : IHaveKey
	{
		public GetObjectByKey(string key)
		{
			Key = key;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public string Key { get; }

        public Expression<Func<T, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Key == Key;
        }
    }
}