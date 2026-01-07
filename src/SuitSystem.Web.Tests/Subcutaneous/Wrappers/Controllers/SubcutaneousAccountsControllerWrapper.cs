using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousAccountsControllerWrapper
    {

        public static Alert DeleteHold(RemoveAccountHoldAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.DeleteHold(request));
            result.VerifySuccess();
            return result;
        }

        public static EnterprisePropertyAccountModel Details(GetEnterprisePropertyAccountDetailsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, EnterprisePropertyAccountModel>(c => c.Details(request));
            result.VerifySuccess();
            return result;
        }

        public static EnterprisePropertyAccountModel GetEnterprisePropertyAccountDetails(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, EnterprisePropertyAccountModel>(c => c.GetEnterprisePropertyAccountDetails(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAccountExport(PropertySearchRequestAngularModel model)
        {
            var request = model.MapToRequest<GenerateAccountExportToCsvAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.GenerateAccountExport(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateAccountList(PropertySearchRequestAngularModel model)
        {
            var request = model.MapToRequest<GenerateAccountListAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.GenerateAccountList(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertySearchRequestAngularModel Index()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, PropertySearchRequestAngularModel>(c => c.Index());
            result.VerifySuccess();
            return result;
        }

        public static Alert MarkReturned(MarkAccountReturnedByIdAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.MarkReturned(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert MarkMultipleAccountsReturned(MarkMultipleAccountsReturnedAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.MarkMultipleAccountsReturned(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveReturnDate(RemoveReturnDateFromAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.RemoveReturnDate(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveMultipleReturnDates(RemoveMultipleReturnDatesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.RemoveMultipleReturnDates(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveHold(AddHoldToOneAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.SaveHold(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveHoldsForMultipleAccounts(AddHoldToMultipleAccountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.SaveHoldsForMultipleAccounts(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertyAccountSearchResponseModel SearchAccountsWithTextToCreateCase(SearchAccountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, PropertyAccountSearchResponseModel>(c => c.SearchAccountsWithTextToCreateCase(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertyAccountSearchResponseModel SearchAccountsToAddTract(SearchAccountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, PropertyAccountSearchResponseModel>(c => c.SearchAccountsToAddTract(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertyAccountSearchResponseModel SearchAccountsToAddTractPropertyAccount(SearchAccountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, PropertyAccountSearchResponseModel>(c => c.SearchAccountsToAddTractPropertyAccount(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateAccountData(UpdateAccountDataAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.UpdateAccountData(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateLegalStatusInfo(UpdateAccountLegalStatusInfoAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.UpdateLegalStatusInfo(request));
            result.VerifySuccess();
            return result;
        }

        public static PropertyAccountTaxDataAngularModel GetAddTaxesForYearModel(GetAddAccountTaxesForYearAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, PropertyAccountTaxDataAngularModel>(c => c.GetAddTaxesForYearModel(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SaveNewTaxes(CreateAccountTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.SaveNewTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateTaxes(UpdateAccountTaxesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.UpdateTaxes(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteTaxRecord(DeleteAccountTaxRecordAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.DeleteTaxRecord(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteTaxRecordsByYear(DeleteAccountTaxRecordsByYearAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.DeleteTaxRecordsByYear(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteAllTaxRecords(DeleteAllTaxRecordsFromAccountAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.DeleteAllTaxRecords(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateDelinquentTaxStatement(GenerateDelinquentTaxStatementAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.GenerateDelinquentTaxStatement(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateWorksheet(GenerateWorksheetAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.GenerateWorksheet(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert CreateComment(AddPropertyAccountHistoryCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.CreateComment(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateComment(UpdatePropertyAccountHistoryCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.UpdateComment(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert DeleteComment(DeletePropertyAccountHistoryCommentAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.DeleteComment(request));
            result.VerifySuccess();
            return result;
        }

        public static HoldReportRequestModel HoldReportIndex()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, HoldReportRequestModel>(c => c.HoldReportIndex());
            return result;
        }

        public static AccountsWithHoldsSearchResponseModel SearchHolds(HoldReportRequestModel model)
        {
            var request = model.MapToRequest<SearchPropertyAccountsWithHoldsAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, AccountsWithHoldsSearchResponseModel>(c => c.SearchHolds(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveHoldsFromMultipleAccounts(RemoveHoldsFromMultipleAccountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.RemoveHoldsFromMultipleAccounts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert RemoveOneOrAllHoldsFromMultipleAccounts(RemoveMultipleHoldsFromMultipleAccountsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.RemoveOneOrAllHoldsFromMultipleAccounts(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateHoldReport(HoldReportRequestModel model)
        {
            var request = model.MapToRequest<GenerateHoldReportAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.GenerateHoldReport(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTaxRecordsInMapoutFormat(GenerateAccountSearchTaxRecordsInMapoutFormatAngular.Request request, string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<AccountsController, Alert>(c => c.GenerateTaxRecordsInMapoutFormat(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result;
        }

    }
}
