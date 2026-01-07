using System;
using System.Collections.Generic;
using System.Threading;

using EtlGate;

using JetBrains.Annotations;

using NHibernate.Criterion;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence;

namespace SuitSystem.Tests.Core.Fakes
{
	[UsedImplicitly]
	public class RepositoryShim : IRepository
	{
		private static readonly int[] RepositoryLock = Array.Empty<int>();
		private static readonly Dictionary<int, IRepository> ThreadRepositories = new Dictionary<int, IRepository>();

		[System.Diagnostics.DebuggerStepThrough]
		public void Delete<T>(T entity) where T : DomainEntity<T>
		{
			GetRepository().Delete(entity);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public void DeleteAll<T>(IEnumerable<T> items) where T : DomainEntity<T>
		{
			GetRepository().DeleteAll(items);
		}

		public int? ExecuteScalar(string query)
		{
			throw new NotImplementedException();
		}

        public bool Exists<T>(int id)
            where T : DomainEntity<T>
        {
            return GetRepository().Exists<T>(id);
        }

        [System.Diagnostics.DebuggerStepThrough]
		public T Get<T>(int id) where T : DomainEntity<T>
		{
			return GetRepository().Get<T>(id);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public T Get<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
			return GetRepository().Get(whereQuery);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public IReadOnlyList<T> GetAll<T>() where T : BasicDomainEntity
		{
			return GetRepository().GetAll<T>();
		}

		[System.Diagnostics.DebuggerStepThrough]
		public IReadOnlyList<T> GetAll<T>(IDomainQuery<T> whereQuery) where T : BasicDomainEntity
		{
			return GetRepository().GetAll(whereQuery);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public IReadOnlyList<T> GetAll<T>(IDomainCriterion<T> restrictions) where T : BasicDomainEntity
		{
			return GetRepository().GetAll(restrictions);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public IReadOnlyList<T> GetAll<T>(string query, params KeyValuePair<string, object>[] queryParameters) 
		{
			return GetRepository().GetAll<T>(query, queryParameters);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public IReadOnlyList<TProjectionDto> GetAll<TDataType, TProjectionDto>(QueryOver<TDataType> query) where TDataType : BasicDomainEntity
		{
			return GetRepository().GetAll<TDataType, TProjectionDto>(query);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public void Save<T>(T entity) where T : DomainEntity<T>
		{
			GetRepository().Save(entity);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public void SaveOrUpdate<T>(T entity) where T : DomainEntity<T>
		{
			GetRepository().SaveOrUpdate(entity);
		}
		
		[System.Diagnostics.DebuggerStepThrough]
		public T TryGet<T>(int id) where T : DomainEntity<T>
		{
			return GetRepository().TryGet<T>(id);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public T TryGet<T>(IDomainQuery<T> whereQuery) where T : DomainEntity<T>
		{
			return GetRepository().TryGet(whereQuery);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public int ExecuteScalar<T>(IScalarQuery<T> query) where T : BasicDomainEntity
		{
			return GetRepository().ExecuteScalar(query);
		}

		[System.Diagnostics.DebuggerStepThrough]
		public static IRepository GetRepository()
		{
			var id = Thread.CurrentThread.ManagedThreadId;
			if (!ThreadRepositories.TryGetValue(id, out var repository))
			{
				lock (RepositoryLock)
				{
					if (!ThreadRepositories.TryGetValue(id, out repository))
					{
						repository = FakeBootstrapper.CreateRepository();
						ThreadRepositories.Add(id, repository);
					}
				}
			}
			return repository;
		}

		// ReSharper disable once UnusedMember.Global
		public static void WhatDoIHave()
		{
			((RepositoryFake)GetRepository()).WhatDoIHave();
		}

		public static void ResetThreadRepository()
		{
			var id = Thread.CurrentThread.ManagedThreadId;
			if (ThreadRepositories.ContainsKey(id))
			{
				ThreadRepositories[id] = FakeBootstrapper.CreateRepository();
			}
		}

		public IReadOnlyList<Record> ExecuteRawSqlQuery(IRawSqlQuery query, int? timeout = null)
		{
			throw new NotImplementedException();
		}
	}
}