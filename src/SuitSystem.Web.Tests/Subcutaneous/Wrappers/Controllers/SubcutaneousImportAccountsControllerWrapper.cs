using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousImportAccountsControllerWrapper
    {

        public static ImportAccountsModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ImportAccountsController, ImportAccountsModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static ImportAccountsModel ListMatchingAccounts(ImportAccountsModel model)
        {
            var request = model.MapToRequest<GetImportAccountsAndCreateBatchAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<ImportAccountsController, ImportAccountsModel>(c => c.ListMatchingAccounts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAccountExport(ImportAccountsModel model)
        {
            var request = model.MapToRequest<GenerateImportAccountsExportAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<ImportAccountsController, Alert>(c => c.GenerateAccountExport(request));
            result.VerifySuccess();
            return result;
        }

        public static ImportAccountsModel UpdateHolds(ImportAccountsModel model)
        {
            var request = model.MapToRequest<UpdateHoldsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<ImportAccountsController, ImportAccountsModel>(c => c.UpdateHolds(request));
            result.VerifySuccess();
            return result;
        }

        public static SessionModel ImportAccountsFromFile(ImportAccountsModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ImportAccountsController, SessionModel>(c => c.ImportAccountsFromFile(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UploadFile()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<ImportAccountsController, Alert>(c => c.UploadFile());
            result.VerifySuccess();
            return result;
        }

    }
}
