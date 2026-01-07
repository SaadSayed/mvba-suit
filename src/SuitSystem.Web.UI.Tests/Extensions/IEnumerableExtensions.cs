using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Tests.Core.Extensions;

namespace SuitSystem.Web.UI.Tests.Extensions
{
	public static class IEnumerableExtensions
	{
		public static void DeleteAll<T>(this IEnumerable<T> entities) where T : DomainEntity<T>
		{
			var saveService = IoCUtility.GetInstance<ISaveService>();

			foreach (var entity in entities)
			{
				saveService.Delete<Tract>(entity.Id);
			}
		}

		public static T RandomOrDefault<T>(this IEnumerable<T> source)
		{
			return source.Shuffle().FirstOrDefault();
		}
	}
}