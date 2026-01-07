using System.Collections.Generic;

using MvbaCore.Collections;

namespace SuitSystem.Core.Domain
{
	public static class IPersistentListTExtensions
	{
		public static IPersistentList<T> SetInternalList<T>(this IPersistentList<T> list, IList<T> actual) where T : class
		{
			list.Actual = actual;
			return list;
		}
	}
}