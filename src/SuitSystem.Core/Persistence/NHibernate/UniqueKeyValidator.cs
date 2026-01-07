using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore;

using NHibernate.Criterion;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Persistence.NHibernate
{
	public interface IUniqueKeyValidator
	{
		Notification VerifyIsUnique<T>(T entity) where T : DomainEntity<T>;
	}

	[UsedImplicitly]
	public class UniqueKeyValidator : IUniqueKeyValidator
	{
		private readonly ICriteriaFactory _criteriaFactory;
		private readonly IUnitOfWork _unitOfWork;

		[System.Diagnostics.DebuggerStepThrough]
		public UniqueKeyValidator(
			IUnitOfWork unitOfWork, 
			ICriteriaFactory criteriaFactory)
		{
			_unitOfWork = unitOfWork;
			_criteriaFactory = criteriaFactory;
		}

		public Notification VerifyIsUnique<T>(T entity) where T : DomainEntity<T>
		{
			var notification = Notification.Empty;
			var naturalKeys = entity.GetNaturalKeys().ToList();
			if (!naturalKeys.Any())
			{
				return notification;
			}

			var session = _unitOfWork.CurrentSession;

			var type = entity.GetType();
			if (type.Name.EndsWith("Proxy"))
			{
				type = type.BaseType;
			}
			var criteria = session.CreateCriteria(type)
				.Add(Restrictions.Not(Restrictions.Eq(nameof(DomainEntity.Id), entity.Id)))
				.SetMaxResults(1);

			foreach (var naturalKey in naturalKeys)
			{
				GetCriteriaList(entity, naturalKey).ForEach(criterion => criteria.Add(criterion));
			}

			var fullList = criteria.List();
			var castToT = fullList.Cast<T>().ToList();
			var list = castToT.Where(x => !ReferenceEquals(x, entity));
			if (list.Any())
			{
				var count = naturalKeys.Count;
				var keyCountWord = count == 1 ? "" : count == 2 ? "pair " : "combination ";
				notification = Notification.ErrorFor("{0} with same {1} {2}already exists", typeof(T).Name, naturalKeys.Select(x => x.Name).OrderBy(x => x).Join(", "), keyCountWord);
			}

			return notification;
		}

		private static string GetComponentKeyName(PropertyInfo naturalKey, PropertyInfo componentKey)
		{
			return $"{naturalKey.Name}.{GetKeyName(componentKey)}";
		}

		private IEnumerable<AbstractCriterion> GetCriteriaList<T>(T entity, PropertyInfo naturalKey)
		{
			if (typeof(Component).IsAssignableFrom(naturalKey.PropertyType))
			{
				var componentValue = naturalKey.GetValue(entity, null) ?? Activator.CreateInstance(naturalKey.PropertyType);
				var componentKeys = ((Component)componentValue).GetComponentKeys();
				foreach (var componentKey in componentKeys)
				{
					yield return _criteriaFactory.GetCriterion(GetComponentKeyName(naturalKey, componentKey), componentKey.PropertyType, componentKey.GetValue(componentValue, null));
				}
			}
			else
			{
				yield return _criteriaFactory.GetCriterion(GetKeyName(naturalKey), naturalKey.PropertyType, naturalKey.GetValue(entity, null));
			}
		}

		private static string GetKeyName(PropertyInfo key)
		{
			return typeof(DomainEntity).IsAssignableFrom(key.PropertyType)
				? $"{key.Name}.{nameof(DomainEntity.Id)}"
				: key.Name;
		}
	}
}