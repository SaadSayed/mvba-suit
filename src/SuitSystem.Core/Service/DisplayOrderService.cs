using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    public interface IDisplayOrderService
    {
        void ReAssignDisplayOrder<T>([NotNull] IEnumerable<int> source, [NotNull] IList<T> entities)
            where T : DomainEntity<T>, IDisplayOrder;
    }

    public class DisplayOrderService : IDisplayOrderService
    {
        public void ReAssignDisplayOrder<T>(IEnumerable<int> source, IList<T> entities)
            where T : DomainEntity<T>, IDisplayOrder
        {
            var displayOrderNumber = 1;
            foreach (var id in source)
            {
                var value = id;
                var entity = entities.FirstOrDefault(x => x.Id == value);
                if (!(entity is null))
                {
                    entity.DisplayOrderNumber = displayOrderNumber++;
                }
            }

            entities.NormalizeDisplayOrderNumbers();
        }
    }
}