using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service.eFileTexas.MessageHandlers
{
    public class KeyedEntityCache<T>
        where T : KeyEntity<T>
    {
        private readonly Dictionary<int, T> _byId = new Dictionary<int, T>();
        private readonly Dictionary<string, T> _byKey = new Dictionary<string, T>();
        private readonly bool _fetchMissing;
        private readonly Func<int, T> _fetchOneById;
        private readonly Func<string, T> _fetchOneByKey;
        private readonly Func<IEnumerable<T>> _getAll;
        private readonly bool _providedItems;
        private readonly HashSet<string> _tried = new HashSet<string>();

        protected KeyedEntityCache(Func<int, T> fetchOneById, Func<string, T> fetchOneByKey, Func<IEnumerable<T>> getAll, bool fetchMissing = true, bool hasAll = false)
        {
            HasAll = hasAll;
            _providedItems = false;
            _fetchOneById = fetchOneById;
            _fetchOneByKey = fetchOneByKey;
            _getAll = getAll;
            _fetchMissing = fetchMissing;
        }

        protected KeyedEntityCache([NotNull] [ItemNotNull] IEnumerable<T> items, Func<int, T> fetchOneById, Func<string, T> fetchOneByKey, Func<IEnumerable<T>> getAll, bool fetchMissing = false, bool hasAll = false)
            : this(fetchOneById, fetchOneByKey, getAll, fetchMissing, hasAll)
        {
            AddRange(items);
            _providedItems = true;
        }

        public bool HasAll { get; private set; }

        [CanBeNull]
        public T TryGet([CanBeNull] string key)
        {
            if (key is null)
            {
                return null;
            }

            if (_byKey.TryGetValue(key, out var item) || _tried.Contains(key))
            {
                return item;
            }

            if (_tried.Contains(key) || HasAll)
            {
                throw new ArgumentOutOfRangeException(typeof(T).Name + " with key " + key + " not found.");
            }

            _tried.Add(key);
            if (!_fetchMissing)
            {
                if (_providedItems)
                {
                    return null;
                }

                throw new ArgumentException(typeof(T).Name + " with key " + key + " is not cached and FetchMissing is disabled.");
            }

            item = _fetchOneByKey(key);
            if (item is null)
            {
                return null;
            }

            Cache(item);
            if (!_byKey.ContainsKey(key))
            {
                _byKey.Add(key, item); // happens when type is user and key is for user that resolves to a different key i.e. molvera -> mgarcia; save both
            }

            return item;
        }

        [NotNull]
        public T Get([NotNull] string key)
        {
            // ReSharper disable once ConditionIsAlwaysTrueOrFalse
            if (key is null)
            {
                throw new ArgumentNullException(nameof(key), "cannot be null");
            }

            if (_byKey.TryGetValue(key, out var item))
            {
                return item;
            }

            if (_tried.Contains(key) || HasAll)
            {
                throw new ArgumentOutOfRangeException(typeof(T).Name + " with key " + key + " not found.");
            }

            _tried.Add(key);
            if (!_fetchMissing)
            {
                throw new ArgumentException(typeof(T).Name + " with key " + key + " is not cached and FetchMissing is disabled.");
            }

            item = _fetchOneByKey(key);
            if (item is null)
            {
                throw new ArgumentOutOfRangeException(typeof(T).Name + " with key " + key + " not found.");
            }

            Cache(item);
            if (!_byKey.ContainsKey(key))
            {
                _byKey.Add(key, item); // happens when type is user and key is for user that resolves to a different key i.e. molvera -> mgarcia; save both
            }

            return item;
        }

        [NotNull]
        public T Get(int id)
        {
            if (_byId.TryGetValue(id, out var item))
            {
                return item;
            }

            if (!_fetchMissing)
            {
                throw new ArgumentException(typeof(T).Name + " with id " + id + " is not cached and FetchMissing is disabled.");
            }

            if (HasAll)
            {
                throw new ArgumentOutOfRangeException(typeof(T).Name + " with id " + id + " not found.");
            }

            item = _fetchOneById(id);
            Cache(item);

            return item;
        }

        [CanBeNull]
        public T TryGet(int id)
        {
            if (_byId.TryGetValue(id, out var item))
            {
                return item;
            }
            if (!_fetchMissing)
            {
                return null;
            }
            if (HasAll)
            {
                return null;
            }
            item = _fetchOneById(id);
            if (item is null)
            {
                return null;
            }
            Cache(item);

            return item;
        }

        private bool Cache([CanBeNull] T item)
        {
            if (item is null)
            {
                return true;
            }

            var isNew = false;
            if (!_byKey.ContainsKey(item.Key))
            {
                _byKey.Add(item.Key, item);
                isNew = true;
            }

            if (!_byId.ContainsKey(item.Id))
            {
                _byId.Add(item.Id, item);
                isNew = true;
            }

            _tried.Add(item.Key);
            return isNew;
        }

        public void Add([NotNull] T item)
        {
            if (Cache(item))
            {
                HasAll = false;
            }
        }

        public void AddRange(IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                Cache(item);
            }
        }

        public bool ContainsKey([NotNull] string key)
        {
            if (!_fetchMissing)
            {
                return _byKey.ContainsKey(key);
            }
            return !(TryGet(key) is null);
        }

        public IReadOnlyList<T> ToList()
        {
            if (!HasAll)
            {
                AddRange(_getAll());
                HasAll = true;
            }

            return _byKey.Values.ToArray();
        }
    }
}