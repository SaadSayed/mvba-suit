using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Persistence.NHibernate;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Persistence
{
	public interface ICachingRepository
	{
		[NotNull]
		T GetById<T>(int id) where T : DomainEntity<T>;

		[CanBeNull]
		T TryGetById<T>(int id) where T : DomainEntity<T>;

		[NotNull]
		T GetByKey<T>([NotNull] string key) where T : KeyEntity<T>;

		[CanBeNull]
		T TryGetByKey<T>([NotNull] string key) where T : KeyEntity<T>;

		void Evict<T>([NotNull] T domainEntity) where T : DomainEntity<T>;

		void EvictAll();

		IReadOnlyList<T> GetAll<T>() where T : DomainEntity<T>;
	}

	[UsedImplicitly]
	public class CachingRepository : ICachingRepository
	{
		private const string IdKeyPrefix = "__id";
		private readonly HashSet<Type> _haveAll;
		private readonly Dictionary<Type, Dictionary<string, object>> _cached;
		private readonly IRepository _repository;
		private readonly IUnitOfWork _unitOfWork;

		[DebuggerStepThrough]
		public CachingRepository(
			IRepository repository,
			IUnitOfWork unitOfWork)
		{
			if (EnvironmentExtensions.IsBuildServer())
			{
				_cached = new Dictionary<Type, Dictionary<string, object>>();
				_haveAll = new HashSet<Type>();
			}

			_repository = repository;
			_unitOfWork = unitOfWork;
		}

		public T GetById<T>(int id) where T : DomainEntity<T>
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return _repository.Get<T>(id);
			}

			var idKey = GetIdStorageKey(id);
			var item = TryGetDomainEntityForKey<T>(idKey);
			if (item is null)
			{
				item = _repository.Get<T>(id);
				Cache(item);
			}
			return item;

		}

		public T TryGetById<T>(int id) where T : DomainEntity<T>
		{
			return _repository.TryGet<T>(id);
		}

		public T GetByKey<T>(string key) where T : KeyEntity<T>
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return _repository.Get(new GetObjectByKey<T>(key));
			}

			var item = TryGetDomainEntityForKey<T>(key);
			if (item is null)
			{
				item = _repository.Get(new GetObjectByKey<T>(key));
				Cache(item);
			}
			
			return item;
		}

		public T TryGetByKey<T>(string key) where T : KeyEntity<T>
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return _repository.TryGet(new GetObjectByKey<T>(key));
			}

			var item = TryGetDomainEntityForKey<T>(key);
			if (item is null && !_haveAll.Contains(typeof(T)))
			{
				item = _repository.TryGet(new GetObjectByKey<T>(key));
				Cache(item);
			}

			return item;
		}

		[NotNull]
		private IDictionary<string, object> GetOrCreateLookupForType<T>()
		{
			if (!_cached.TryGetValue(typeof(T), out var lookupByKey))
			{
				lookupByKey = new Dictionary<string, object>();
				_cached.Add(typeof(T), lookupByKey);
			}

			return lookupByKey;
		}

		[CanBeNull]
		private T TryGetDomainEntityForKey<T>(string storageKey) where T: DomainEntity<T>
		{
			var lookup = GetOrCreateLookupForType<T>();
			if (lookup.TryGetValue(storageKey, out object item))
			{
				return (T)item;
			}

			return null;
		}

		private void Clear()
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return;
			}

			_cached.Clear();
			_haveAll.Clear();
		}

		public void Evict<T>(T domainEntity) 
			where T: DomainEntity<T>
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return;
			}

			var lookupByKey = GetOrCreateLookupForType<T>();

			if (!lookupByKey.Any())
			{
				return;
			}

			var idKey = GetIdStorageKey(domainEntity.Id);
			lookupByKey.Remove(idKey);
			if (domainEntity is IHaveKey item)
			{
				lookupByKey.Remove(item.Key);
			}

			EvictFromUnitOfWork(domainEntity);
		}

		private static string GetIdStorageKey(int id) 
		{
			var key = IdKeyPrefix + id;
			return key;
		}

		private void EvictFromUnitOfWork(object domainEntity)
		{
			try
			{
				_unitOfWork.CurrentSession.Evict(domainEntity);
			}
			catch
			{
			}
		}

		public void EvictAll()
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return;
			}

			foreach (var lookupByKey in _cached.Values)
			{
				foreach (var domainEntity in lookupByKey.Values.Distinct())
				{
					EvictFromUnitOfWork(domainEntity);
				}

				lookupByKey.Clear();
			}
			Clear();
		}

		public IReadOnlyList<T> GetAll<T>()
			where T : DomainEntity<T>
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return _repository.GetAll<T>(); 
			}

			var lookupByKey = GetOrCreateLookupForType<T>();
			if (_haveAll.Contains(typeof(T)))
			{
				return lookupByKey.Values.Cast<T>().Distinct().ToList();
			}

			lookupByKey.Clear();

			var items = _repository.GetAll<T>();

			foreach (var item in items)
			{
				Cache(item);
			}

			_haveAll.Add(typeof(T));

			return items;
		}

		private void Cache<T>([CanBeNull] T domainEntity) where T : DomainEntity<T>
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return;
			}
			if (domainEntity is null)
			{
				return;
			}

			var idKey = GetIdStorageKey(domainEntity.Id);
			Cache(domainEntity, idKey);

			if (domainEntity is IHaveKey item)
			{
				Cache(domainEntity, item.Key);
			}
			if (domainEntity is Subjurisdiction subjurisdiction)
			{
				// cache the parent object too
				subjurisdiction.Jurisdiction = GetByKey<Jurisdiction>(subjurisdiction.Jurisdiction.Key);
			}
		}

		private void Cache<T>([NotNull] T domainEntity, [NotNull] string key)
			where T : DomainEntity<T>
		{
			if (!EnvironmentExtensions.IsBuildServer())
			{
				return;
			}

			var lookupByKey = GetOrCreateLookupForType<T>();
			if (!lookupByKey.TryGetValue(key, out var item))
			{
				lookupByKey.Add(key, domainEntity);
			}
			else if (!ReferenceEquals(item, domainEntity))
			{
				if (EnvironmentExtensions.IsProgrammerBox())
				{
					// if this happens you're probably creating test objects
					// that get saved to the repository for each test, try
					// saving them in Before_first_test instead
					throw new ArgumentException("Found different existing object in cache for " + typeof(T).Name + " with key " + key);
				}
			}
		}
	}
}