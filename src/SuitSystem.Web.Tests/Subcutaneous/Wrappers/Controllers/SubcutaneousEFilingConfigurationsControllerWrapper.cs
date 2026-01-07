using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousEFilingConfigurationsControllerWrapper
    {

        public static Alert CopyEFilingConfiguration(CopyEFilingConfigurationAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, Alert>(c => c.CopyEFilingConfiguration(request));
            result.VerifySuccess();
            return result;
        }

        public static EFilingConfigurationModel PasteEFilingConfiguration(SelectedEFilingCodes model, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, EFilingConfigurationModel>(c => c.PasteEFilingConfiguration(model));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static EFilingConfigurationModel PasteFilingCodeConfigurations(SelectedEFilingCodes model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, EFilingConfigurationModel>(c => c.PasteFilingCodeConfigurations(model));
            result.VerifySuccess();
            return result;
        }

        public static EFilingConfigurationModel PastePartyConfigurations(SelectedEFilingCodes model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, EFilingConfigurationModel>(c => c.PastePartyConfigurations(model));
            result.VerifySuccess();
            return result;
        }

        public static SavedEFilingConfigurationModel SaveEFilingConfiguration(EFilingConfigurationModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, SavedEFilingConfigurationModel>(c => c.SaveEFilingConfiguration(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveFilingCodeConfiguration(SelectedEFilingCodes model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, Alert>(c => c.SaveFilingCodeConfiguration(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert ClearFilingCodeConfiguration(SelectedEFilingCodes model)
        {
            var request = model.MapToRequest<ClearFilingCodeConfigurationAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, Alert>(c => c.ClearFilingCodeConfiguration(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SavePartyConfiguration(SelectedEFilingCodes model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, Alert>(c => c.SavePartyConfiguration(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeletePartyConfigurations(SelectedEFilingCodes model)
        {
            var request = model.MapToRequest<DeletePartyConfigurationsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, Alert>(c => c.DeletePartyConfigurations(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteFilingCodeConfigurations(SelectedEFilingCodes model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<EFilingConfigurationsController, Alert>(c => c.DeleteFilingCodeConfigurations(model));
            result.VerifySuccess();
            return result;
        }

    }
}
