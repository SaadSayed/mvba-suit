using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.Converters.DropDownLists
{
    [UsedImplicitly]
    public sealed class CountriesDropDownList
    {
        public static DropDownListItemModel GetItem(Country x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }
    }
}