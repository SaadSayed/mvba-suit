using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.Converters.DropDownLists
{
    [UsedImplicitly]
    public sealed class CourtNumbersDropDownList
    {
        public static KeyValue GetItem(StateCourt x)
        {
            if (x is null)
            {
                return new KeyValue();
            }

            return new KeyValue(x.Id, x.Id.ToString(), x.CourtNumber);
        }
    }
}