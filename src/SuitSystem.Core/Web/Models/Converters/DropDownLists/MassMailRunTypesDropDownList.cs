using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.Converters.DropDownLists
{
    [UsedImplicitly]
    public sealed class MassMailRunTypesDropDownList
    {
        public static DropDownListItemModel GetItem(MassMailRunType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }
    }
}