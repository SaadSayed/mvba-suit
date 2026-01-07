using SuitSystem.Core;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousBatchesControllerWrapper
    {

        public static BatchListModel AddToBatch(AddToBatchAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchListModel>(c => c.AddToBatch(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchListModel AssignBatchesToUser(AssignBatchesToUserAngular.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchListModel>(c => c.AssignBatchesToUser(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static BatchModel CalculateTaxes(CalculateBatchPropertyAccountTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchModel>(c => c.CalculateTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static SuitCaseEditModel ContinueToCreateCaseFromBatch(ContinueToCreateCaseFromBatchAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, SuitCaseEditModel>(c => c.ContinueToCreateCaseFromBatch(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchListModel Create(CreateBatchAngular.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchListModel>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

        public static SuitCaseEditModel CreateCaseFromBatch(CreateCaseFromSelectedPropertyAccountsAngular.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, SuitCaseEditModel>(c => c.CreateCaseFromBatch(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static Alert DeleteAccounts(DeleteBatchAccountsAngular.Request request, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, Alert>(c => c.DeleteAccounts(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result;
        }

        public static BatchListModel DeleteMultipleBatches(DeleteMultipleBatchesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchListModel>(c => c.DeleteMultipleBatches(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchAccountsModel LoadAccounts(LoadBatchAccountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchAccountsModel>(c => c.LoadAccounts(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAccountList(ExportBatchToWordAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, Alert>(c => c.GenerateAccountList(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAccountExport(ExportBatchToExcelAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, Alert>(c => c.GenerateAccountExport(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateDelinquentTaxStatements(GenerateBatchDelinquentTaxStatementsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, Alert>(c => c.GenerateDelinquentTaxStatements(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateWorksheets(GenerateBatchWorksheetsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, Alert>(c => c.GenerateWorksheets(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchListModel List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchListModel>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static AssignBatchesToUserModel ListUsersForBatches()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, AssignBatchesToUserModel>(c => c.ListUsersForBatches());
            result.VerifySuccess();
            return result;
        }

        public static BatchListModel Sort(SortBatchesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchListModel>(c => c.Sort(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchModel New()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchModel>(c => c.New());
            result.VerifySuccess();
            return result;
        }

        public static Alert NormalizeDisplayOrderNumbers(NormalizeBatchDisplayOrderNumbersAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, Alert>(c => c.NormalizeDisplayOrderNumbers(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchListModel SetDefaultBatch(SetDefaultBatchAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchListModel>(c => c.SetDefaultBatch(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchInfoModel ShowBatchInfo(ShowBatchInfoAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchInfoModel>(c => c.ShowBatchInfo(request));
            result.VerifySuccess();
            return result;
        }

        public static BatchUpdateModel Update(UpdateBatchAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, BatchUpdateModel>(c => c.Update(request));
            result.VerifySuccess();
            return result;
        }


        public static BatchModel Save(BatchModel model)
        {
            var request = model.MapToRequest<CreateBatchFromAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<BatchesController, AngularResponseModel<BatchModel>>(c => c.Save(request));
            result.VerifySuccess();
            return result.Item;
        }

    }
}
