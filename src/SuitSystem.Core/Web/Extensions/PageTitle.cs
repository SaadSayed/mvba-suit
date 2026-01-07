using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Extensions
{
    public static class PageTitle
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public static readonly string Add = "Add New";
        public static readonly string Edit = "Edit";

        private static string GetOperation(int itemId)
        {
            return itemId > 0 ? Edit : Add;
        }

        public static string GetTitle<TDomain>(int itemId)
            where TDomain : DomainEntity<TDomain>, new()
        {
            return GetTitle<TDomain>(GetOperation(itemId));
        }

        private static string GetTitle<TDomain>(string operation)
            where TDomain : DomainEntity<TDomain>, new()
        {
            return $"{operation} {DomainEntityUIDescription.GetFor(typeof(TDomain))}";
        }
    }
}