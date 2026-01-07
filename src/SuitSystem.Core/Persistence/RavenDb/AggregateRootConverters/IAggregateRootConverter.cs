using System;

namespace SuitSystem.Core.Persistence.RavenDb.AggregateRootConverters
{
	public interface IAggregateRootConverter
	{
		bool IsMatch(Type type);
		object Get(int id);
	}
}