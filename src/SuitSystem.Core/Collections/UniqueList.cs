using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Collections
{
    public class UniqueList<T> : IList<T>
		where T : DomainEntity<T>
	{
		private readonly IList<T> _items = new List<T>();

		public UniqueList(IEnumerable<T> items)
		{
			items.ForEach(Add);
		}

		public UniqueList()
		{
		}

		public IEnumerator<T> GetEnumerator()
		{
			return _items.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(T item)
		{
			if (CanAdd(_items, item))
			{
				_items.Add(item);
			}
		}

		public void Clear()
		{
			_items.Clear();
		}

		public bool Contains(T item)
		{
			return _items.Contains(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			_items.CopyTo(array, arrayIndex);
		}

		public bool Remove(T item)
		{
			return _items.Remove(item);
		}

		public int Count => _items.Count;
		public bool IsReadOnly => _items.IsReadOnly;

		public int IndexOf(T item)
		{
			return _items.IndexOf(item);
		}

		public void Insert(int index, T item)
		{
			if (CanAdd(_items, item))
			{
				_items.Insert(index, item);
			}
		}

		public void RemoveAt(int index)
		{
			_items.RemoveAt(index);
		}

		public T this[int index]
		{
			get => _items[index];
			set
			{
				if (index >= _items.Count || index < 0)
				{
					throw new ArgumentOutOfRangeException(nameof(index), "Index was out of range. Must be non-negative and less than the size of the collection");
				}

				if (CanAdd(_items, value))
				{
					_items[index] = value;
					return;
				}

				var list = _items.ToList();
				list.RemoveAt(index);
				if (CanAdd(list, value))
				{
					_items[index] = value;
				}
			}
		}

		private static bool CanAdd(ICollection<T> items, [CanBeNull]T item)
		{
			if (item is null)
			{
				return false;
			}
			if (item.HasOnlyDefaultNaturalKeys())
			{
				return false;
			}
			return !items.Contains(item);
		}
	}
}