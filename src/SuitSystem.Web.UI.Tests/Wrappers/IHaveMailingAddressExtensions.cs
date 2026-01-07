using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public static class IHaveMailingAddressExtensions
    {
        public static T EnableMailingAddress<T>(this T item) where T : IHaveMailingAddress
        {
            item.UiState(
                x => AddressWrapper.AddMailingAddress(x).CheckIt()
            );
            return item;
        }
    }
}