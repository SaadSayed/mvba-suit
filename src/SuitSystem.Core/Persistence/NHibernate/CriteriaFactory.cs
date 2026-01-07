using System;
using System.Reflection;

using MvbaCore;

using NHibernate.Criterion;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Persistence.NHibernate
{
	public interface ICriteriaFactory
	{
		AbstractCriterion GetCriterion(string keyName, Type keyType, object keyValue);
	}

	public class CriteriaFactory : ICriteriaFactory
	{
		public AbstractCriterion GetCriterion(string keyName, Type keyType, object keyValue)
		{
			if (keyValue is null)
			{
				return Restrictions.IsNull(keyName);
			}
			if (keyType == typeof(string))
			{
				return Restrictions.InsensitiveLike(keyName, keyValue.ToString(), MatchMode.Exact);
			}
			if (keyType.IsEnum)
			{
				return Restrictions.Eq(keyName, (int)keyValue);
			}
			if (typeof(DomainEntity).IsAssignableFrom(keyType))
			{
				return Restrictions.Eq(keyName, ((DomainEntity)keyValue).Id);
			}
			if (typeof(NamedConstant).IsAssignableFrom(keyType))
			{
				return Restrictions.Eq(keyName, GetNamedConstantUserTypeValue(keyValue, keyType));
			}
			return Restrictions.Eq(keyName, keyValue);
		}

		private static object GetNamedConstantUserTypeValue(object keyValue, Type keyType)
		{
			// ReSharper disable once PossibleNullReferenceException
			var method = keyType.BaseType.GetMethod("GetFor", BindingFlags.Public | BindingFlags.Static);
			// ReSharper disable once PossibleNullReferenceException
			return method.Invoke(null, new object[] { ((NamedConstant)keyValue).Key });
		}
	}
}