using System;
using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public static class ICanSetCountryExtensions
    {
        public static T SetAddressCountry<T>(this T item, Country country, Func<IBrowserContext, IAmSelectionInput> countryControlFunc, Func<IBrowserContext, IAmSelectionInput> stateControlFunc) where T : ICanSetCountry
        {
            var states = State.GetAll()
                .Where(x => x.Country == country)
                .Where(x => x.IsState)
                .ToArray();
            item.UiState("Select country type " + country.Description,
                x => x.WaitUntil(y =>
                    {
                        try
                        {
                            return countryControlFunc(y).HasOption("Australia");
                        }
                        catch (NullReferenceException)
                        {
                            return false;
                        }
                    }
                    , errorMessage:"wait for Country ddl to render"),
                x => countryControlFunc(x).Select(country.Description)
            );
            if (states.Any())
            {
                var state = states.First().Description;
                item.UiState("wait for " + country.Description + " states to populate with " + state,
                    x => x.WaitUntil(y =>
                    {
                        try
                        {
                            return stateControlFunc(y).HasOption(state);
                        }
                        catch (NullReferenceException)
                        {
                            return false;
                        }
                    }));
            }
            return item;
        }

        public static T SetMailingAddressCountry<T>(this T item, Country country) where T : ICanSetCountry
        {
            return item.SetAddressCountry(country, AddressWrapper.Controls.MailingAddressPrefix.CountryType, AddressWrapper.Controls.MailingAddressPrefix.State);
        }

        public static T SetServiceAddressCountry<T>(this T item, Country country) where T : ICanSetCountry
        {
            return item.SetAddressCountry(country, AddressWrapper.Controls.ServiceAddressPrefix.CountryType, AddressWrapper.Controls.ServiceAddressPrefix.State);
        }
    }
}