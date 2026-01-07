using System;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.eFilingSettings_React
{
    public static class Common
    {
        public static void SetRequiredFields(EFileTexasSettingsReactModel model)
        {
            var efilingOptions = SubcutaneousListsControllerWrapper.GetEFilingApiOptions();
            var selectedEFilingOption = efilingOptions[new Random().Next(efilingOptions.Count)];
            model.EFilingApi = new KeyAndDescriptionReactModel(selectedEFilingOption.Identifier, selectedEFilingOption.DisplayText);

            var accounts = SubcutaneousListsControllerWrapper.GetEFileTexasPaymentAccounts();
            var selectedAccount = accounts[new Random().Next(accounts.Count)];
            model.PaymentAccountInfo = new KeyAndDescriptionReactModel(selectedAccount.Identifier, selectedAccount.DisplayText);
        }
    }
}