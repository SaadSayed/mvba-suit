using System;

using JetBrains.Annotations;

using NHibernate;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Tests.Core.Fakes
{
	[UsedImplicitly]
	public class UnitOfWorkFake : IUnitOfWork
	{
		public void Dispose()
		{
		}

		public ISession CurrentSession => throw new NotImplementedException();
		// ReSharper disable once UnassignedGetOnlyAutoProperty
		public ITransaction CurrentTransaction { get; }

		public void Commit(bool errorIfNoTransaction=true)
		{
			ThreadExtensions.ClearSessionKeys();
		}

		public void Rollback()
		{
			ThreadExtensions.ClearSessionKeys();
		}

        public void Save<T>(T entity)
            where T : DomainEntity<T>
        {
            throw new NotImplementedException();
        }

        public void Delete<T>(T entity)
            where T : DomainEntity<T>
        {
            throw new NotImplementedException();
        }

        public void SaveOrUpdate<T>(T entity)
            where T : DomainEntity<T>
        {
            throw new NotImplementedException();
        }

        public void Reinitialize()
		{
			throw new NotImplementedException();
		}

		public bool UpdateTouchedEntities { get; set; }
	}
}