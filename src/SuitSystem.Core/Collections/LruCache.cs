using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace SuitSystem.Core.Collections
{
    public class LruCache<TKey, TValue> where TValue : class
    {
        private readonly int _capacity;
        private readonly object _lock = new object();
        private readonly ConcurrentDictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> _lookup;
        private readonly LinkedList<KeyValuePair<TKey, TValue>> _orderedItems;

        public LruCache(int capacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be at least 1");
            }

            _lookup = new ConcurrentDictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>(
                Environment.ProcessorCount * 2, capacity);
            _orderedItems = new LinkedList<KeyValuePair<TKey, TValue>>();
            _capacity = capacity;
        }

        // Private helper to move node to the end of the list.
        // This part still requires a lock due to the LinkedList being non-thread-safe.
        private void UpdateNode(LinkedListNode<KeyValuePair<TKey, TValue>> node)
        {
            lock (_lock)
            {
                if (_orderedItems.Last != node)
                {
                    _orderedItems.Remove(node);
                    _orderedItems.AddLast(node);
                }
            }
        }

        [CanBeNull]
        public TValue this[TKey key]
        {
            get
            {
                if (_lookup.TryGetValue(key, out var node))
                {
                    UpdateNode(node);
                    return node.Value.Value;
                }
                // ReSharper disable once PreferConcreteValueOverDefault
                return default(TValue);
            }
        }

        [ContractAnnotation("=>true, value:notnull; =>false, value:null")]
        public bool TryGetValue(TKey key, out TValue value)
        {
            // ReSharper disable once PreferConcreteValueOverDefault
            value = default;
            if (!_lookup.TryGetValue(key, out var node))
            {
                return false;
            }

            UpdateNode(node);
            value = node.Value.Value;
            return true;
        }

        public void Add([NotNull] TKey key, TValue value)
        {
            var newNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(new KeyValuePair<TKey, TValue>(key, value));

            // This lock is only for synchronizing with the LinkedList
            lock (_lock)
            {
                // If the key exists, update and move.
                if (_lookup.TryGetValue(key, out var existingNode))
                {
                    _lookup.TryUpdate(key, newNode, existingNode);
                    _orderedItems.Remove(existingNode);
                    _orderedItems.AddLast(newNode);
                    return;
                }

                // Remove the oldest item if capacity is reached.
                if (_lookup.Count >= _capacity)
                {
                    var firstNode = _orderedItems.First;
                    if (!(firstNode is null))
                    {
                        _lookup.TryRemove(firstNode.Value.Key, out _);
                        _orderedItems.RemoveFirst();
                    }
                }

                // Add the new item.
                _lookup.TryAdd(key, newNode);
                _orderedItems.AddLast(newNode);
            }
        }

        [Pure]
        public bool Contains([NotNull] TKey key)
        {
            // No lock needed here as ConcurrentDictionary is thread-safe.
            return _lookup.ContainsKey(key);
        }
    }
}