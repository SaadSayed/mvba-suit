using MvbaCore;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit
{
    public class OrderDirection : NamedConstant<OrderDirection>
    {
        [DefaultKey]
        public static readonly OrderDirection Ascending = new OrderDirection("ascending", "Ascending", 1);
        public static readonly OrderDirection Descending = new OrderDirection("descending", "Descending", 2);

        private OrderDirection(string key, string description, int displayOrderNumber)
        {
            Description = description;
            DisplayOrderNumber = displayOrderNumber;

            Add(key, this);
        }

        public string Description { get; }
        public int DisplayOrderNumber { get; }

        public static bool HasOrderDirection(string entity)
        {
            return entity == nameof(Case) || entity == nameof(Tract);
        }
    }
}