using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Core.Extensions
{
	public static class UnitOfWorkExtensions
	{
		public static void TryEvict<T>(this IUnitOfWork unitOfWork, T obj) where T: DomainEntity<T>
		{
			try
			{
				unitOfWork.CurrentSession.Evict(obj);
				IoCUtility.GetInstance<ICachingRepository>().Evict(obj);
			}
			catch
			{
			}
		}
	}
}