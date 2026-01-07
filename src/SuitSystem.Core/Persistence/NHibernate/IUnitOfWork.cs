using System;

using NHibernate;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Persistence.NHibernate
{
	public interface IUnitOfWork : IDisposable
	{
		ISession CurrentSession { get; }
		ITransaction CurrentTransaction { get; }
        bool UpdateTouchedEntities { get; set; }
        void Commit(bool errorIfNoTransaction=true);
		void Reinitialize();
		void Rollback();

        void Save<T>(T entity)
            where T : DomainEntity<T>;

        void Delete<T>(T entity)
            where T : DomainEntity<T>;

        void SaveOrUpdate<T>(T entity)
            where T : DomainEntity<T>;
    }
}