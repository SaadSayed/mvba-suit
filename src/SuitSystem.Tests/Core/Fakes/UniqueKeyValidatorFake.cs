using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.NHibernate;

namespace SuitSystem.Tests.Core.Fakes
{
	[UsedImplicitly]
	public class UniqueKeyValidatorFake : IUniqueKeyValidator
	{
		private readonly IRepository _repository;

		[System.Diagnostics.DebuggerStepThrough]
		public UniqueKeyValidatorFake(
			IRepository repository)
		{
			_repository = repository;
		}

		public Notification VerifyIsUnique<T>(T entity) where T : DomainEntity<T>
		{
			var notification = Notification.Empty;
			var naturalKeys = entity.GetNaturalKeys().ToList();
			if (!naturalKeys.Any())
			{
				return notification;
			}

			IList<T> items;
			var repository = _repository;
			if (_repository is RepositoryShim)
			{
				repository = RepositoryShim.GetRepository();
			}
			if (repository is RepositoryFake repositoryFake)
			{
				items = repositoryFake.GetAllNoCheck<T>().Where(x => x.Id != entity.Id).ToList();
			}
			else
			{
				items = _repository.GetAll<T>().Where(x => x.Id != entity.Id).ToList();
			}

            if (!items.Any())
            {
                return notification;
            }

			foreach (var naturalKey in naturalKeys)
            {
                var criteriaList = GetCriteriaList(entity, naturalKey).ToList();
                foreach (var c in criteriaList)
                {
                    var matches = items.Where(c).ToList();
                    items = matches;
                }
            }

			var list1 = items.ToList();
			var list = list1.Where(x => !ReferenceEquals(x, entity));
			if (list.Any())
			{
				var count = naturalKeys.Count;
				var keyCountWord = count == 1 ? "" : count == 2 ? "pair " : "combination ";
				notification = Notification.ErrorFor("{0} with same {1} {2}already exists", DomainEntityUIDescription.GetFor(typeof(T)), naturalKeys.Select(x => x.Name).Join(", "), keyCountWord);
			}

			return notification;
		}

		private static IEnumerable<Func<T, bool>> GetCriteriaList<T>(T entity, PropertyInfo naturalKey)
		{
			if (typeof(Component).IsAssignableFrom(naturalKey.PropertyType))
			{
                // get the value from entity.component.property
				var entityComponent = naturalKey.GetValue(entity, null);
                if (entityComponent is null)
                {
                    yield return other => null != other;
                }
                else
                {
                    var componentKeys = ((Component)entityComponent).GetComponentKeys();
                    foreach (var componentProperty in componentKeys)
                    {
                        var componentPropertyInfo = componentProperty; // fixes "access to foreach value in closure"

                        yield return CompareComponentProperties;
                        continue;

                        bool CompareComponentProperties(T otherEntity)
                        {
                            var otherComponent = naturalKey.GetValue(otherEntity, null);
                            if (otherComponent is null)
                            {
                                return false;
                            }

                            var otherComponentPropertyValue = componentPropertyInfo.GetValue(otherComponent, null);
                            var entityComponentPropertyValue = componentPropertyInfo.GetValue(entityComponent, null);
                            if (otherComponentPropertyValue is null && entityComponentPropertyValue is null)
                            {
                                return true; // indistinguishable
                            }

                            if ((null == entityComponentPropertyValue) != (null == otherComponentPropertyValue))
                            {
                                return false; // one is null and the other isn't, so unique
                            }

                            // both components are not null, compare property values
                            if (componentPropertyInfo.PropertyType == typeof(string))
                            {
                                return entityComponentPropertyValue.ToString().Equals(otherComponentPropertyValue.ToString());
                            }

                            if (componentPropertyInfo.PropertyType.IsEnum)
                            {
                                return otherComponentPropertyValue.Equals((int)entityComponentPropertyValue);
                            }

                            if (typeof(DomainEntity).IsAssignableFrom(componentPropertyInfo.PropertyType))
                            {
                                return otherComponentPropertyValue.Equals(((DomainEntity)entityComponentPropertyValue).Id);
                            }

                            if (typeof(NamedConstant).IsAssignableFrom(componentPropertyInfo.PropertyType))
                            {
                                return otherComponentPropertyValue.Equals(GetNamedConstantUserTypeValue(entityComponentPropertyValue, componentPropertyInfo.PropertyType));
                            }

                            return otherComponentPropertyValue.Equals(entityComponentPropertyValue);
                        }
                    }
                }
            }
			else
			{
                // get the value from entity.property
				yield return GetCriterion<T>(naturalKey, naturalKey.GetValue(entity, null));
			}
		}

        private static Func<T, bool> GetCriterion<T>(PropertyInfo propertyInfo, [CanBeNull] object keyValue)
		{
            if (keyValue is null)
            {
                return x => propertyInfo.GetValue(x, null) == null; // *** do not replace == with is here
            }
            if (propertyInfo.PropertyType == typeof(string))
			{
				return x =>
				{
					var value = propertyInfo.GetValue(x, null);
					if (null == value)
					{
						return false; // one is null and the other isn't, so unique
					}
					return value.ToString().Equals(keyValue.ToString());
				};
			}
			if (propertyInfo.PropertyType.IsEnum)
			{
				return x => propertyInfo.GetValue(x, null).Equals((int)keyValue);
			}
			if (typeof(DomainEntity).IsAssignableFrom(propertyInfo.PropertyType))
			{
				return x =>
                {
                    var saved = ((DomainEntity)keyValue).Id;
                    var saving = ((DomainEntity)propertyInfo.GetValue(x, null)).Id;
                    return saving.Equals(saved);
                };
			}
			if (typeof(NamedConstant).IsAssignableFrom(propertyInfo.PropertyType))
			{
				return x => propertyInfo.GetValue(x, null).Equals(GetNamedConstantUserTypeValue(keyValue, propertyInfo.PropertyType));
			}
			return x =>
            {
                var value = propertyInfo.GetValue(x, null);
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse
                if (value is null)
                {
                    return keyValue is null;
                }
                return value.Equals(keyValue);
            };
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