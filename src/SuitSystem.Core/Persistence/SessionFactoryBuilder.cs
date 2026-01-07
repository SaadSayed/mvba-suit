using NHibernate;

namespace SuitSystem.Core.Persistence
{
	public interface ISessionFactoryBuilder
	{
		ISessionFactory Build();
		void BuildSchema();
		void DropSchema();
	}
}