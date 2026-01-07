using JetBrains.Annotations;

using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.Converters.DropDownLists
{
    [UsedImplicitly]
    public sealed class StatisticReportTypesDropDownList
    {
        public static DropDownListItemModel GetItem(StatisticReportType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }
    }
}