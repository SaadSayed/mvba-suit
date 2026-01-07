using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using SuitSystem.Core.Collections;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;

// ReSharper disable MemberCanBePrivate.Global

namespace SuitSystem.Core.Extensions
{
	public static class ThreadExtensions
	{
        private static readonly AsyncLocal<Dictionary<string, object>> _asyncStorage = new AsyncLocal<Dictionary<string, object>>();

        private static Dictionary<string, object> Storage
        {
            get
            {
                // If the current context doesn't have storage (e.g., first access in a new flow), create it.
                if (_asyncStorage.Value is null)
                {
                    _asyncStorage.Value = new Dictionary<string, object>();
                }
                return _asyncStorage.Value;
            }
        }

        public static T TryGetFromSessionStorage<T>(this string cacheKey, Func<T> dataToCache = null) where T : class
		{
			if (Storage.TryGetValue(cacheKey, out var itemToReturn))
			{
				return (T)itemToReturn;
			}

			var item = dataToCache?.Invoke();
			if (item is null)
			{
				return null;
			}

			// don't cache non-leaf objects as later attempts to fetch sub-lists, i.e. jurisdiction.Subjurisdictions, can fail in NH
			if (typeof(T) == typeof(bool) ||
			    typeof(T) == typeof(string) ||
			    typeof(T) == typeof(PenaltyAndInterestRateCache) || // PenaltyAndInterestRate is a leaf object
				typeof(T) == typeof(HoldCache) || // Hold is a leaf object
				typeof(StandardizeDataloadAddress.DataloadAddress).IsAssignableFrom(typeof(T)) || // is leaf
				typeof(SuitSystem.Core.Common.Messaging.SuitSystem.Messages.Address).IsAssignableFrom(typeof(T)) || // is leaf
				typeof(IDictionary<string, LruCache<string, string>>).IsAssignableFrom(typeof(T)) || // is leaf
				typeof(IList<LawOfficerEFileModel>).IsAssignableFrom(typeof(T)) || // is a leaf object
				typeof(IList<CommonDefendantForDropDownList>).IsAssignableFrom(typeof(T)) || // is a leaf object
				typeof(IList<CommonServicePartyForDropDownList>).IsAssignableFrom(typeof(T)) || // is a leaf object
				typeof(IList<StateCourtForDropDownList>).IsAssignableFrom(typeof(T)) // is a leaf object
                )
			{
				Storage[cacheKey] = item;
			}
			return item;
		}

        [DebuggerStepThrough]
		public static bool TryGetBoolFromSessionStorage(this string cacheKey, bool dataToCache)
		{
			if (Storage.TryGetValue(cacheKey, out var itemToReturn))
			{
				return (bool)itemToReturn;
			}

			Storage[cacheKey] = dataToCache;
			return dataToCache;
		}

		public static DateTime TryGetDateTimeFromSessionStorage(this string cacheKey, Func<DateTime> dataToCache)
		{
			if (Storage.TryGetValue(cacheKey, out var itemToReturn))
			{
				return (DateTime)itemToReturn;
			}

			if (dataToCache is null)
			{
				return default;
			}

			var item = dataToCache();
			if (item == default)
			{
				return default;
			}
			Storage[cacheKey] = item;
			return item;
		}

		public static IList<string> GetSessionKeys()
		{
			return Storage.Keys.ToArray();
		}

		public static void ClearSessionKeys()
		{
            if (!(_asyncStorage.Value is null))
            {
                _asyncStorage.Value.Clear();

                // 2. Set the static reference to null so it's re-initialized on the next access to Storage.
                _asyncStorage.Value = null;
            }
        }

		public static void RemoveKey(string key)
        {
            Storage.Remove(key);
        }
	}
}