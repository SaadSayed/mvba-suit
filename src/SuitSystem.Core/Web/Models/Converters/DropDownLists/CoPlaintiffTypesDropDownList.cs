using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Models.Converters.DropDownLists
{
    [UsedImplicitly]
    public sealed class CoPlaintiffTypesDropDownList
    {
        public static ListItem GetListItem(CoPlaintiffType x)
        {
            if (x is null)
            {
                return new ListItem();
            }

            return new ListItem(x.Id, x.Name);
        }
    }
}