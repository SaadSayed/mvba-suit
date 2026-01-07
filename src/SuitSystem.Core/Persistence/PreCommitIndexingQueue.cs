using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;

namespace SuitSystem.Core.Persistence
{
    [UsedImplicitly]
    public class PreCommitIndexingQueue
    {
        private readonly HashSet<DomainEntity> _itemsToReIndex = new HashSet<DomainEntity>();
        private readonly IList<Tuple<DomainEntity, object[], string[]>> _itemsToDelete = new List<Tuple<DomainEntity, object[], string[]>>();

        public void AddSavedEntity(DomainEntity entity) => _itemsToReIndex.Add(entity);
        public IReadOnlyList<DomainEntity> GetSavedEntities() => _itemsToReIndex.ToList().AsReadOnly();
        public IReadOnlyList<Tuple<DomainEntity, object[], string[]>> GetDeletedEntities() => _itemsToDelete.ToList().AsReadOnly();
        public void Clear()
        {
            _itemsToReIndex.Clear();
            _itemsToDelete.Clear();
        }

        public void AddDeletedEntity<T>(T entity)
            where T : DomainEntity<T>
        {
            var properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var propertyNames = properties.Select(x => x.Name).ToArray();
            var propertyContents = properties.Select(x => GetValue(x, entity)).ToArray();
            _itemsToDelete.Add(new Tuple<DomainEntity, object[], string[]>(entity, propertyContents, propertyNames));
        }

        [CanBeNull]
        private static object GetValue<T>(PropertyInfo x, T entity) where T : DomainEntity<T>
        {
            try
            {
                return x.GetValue(entity, null);
            }
            catch
            {
                return null;
            }
        }
    }
}