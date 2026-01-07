using SuitSystem.Core;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;
using SuitSystem.Web.Controllers.Actions.Dataload;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousDataloadControllerWrapper
    {

        public static DataloadVerifyModel Edit(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadVerifyModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadVerifyModel EditIncludeFilteredLogEntries(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadVerifyModel>(c => c.EditIncludeFilteredLogEntries(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateNewAccountsList(GenerateNewAccountsListAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.GenerateNewAccountsList(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadVerifyModel GetHistory(GetDataloadByKeyAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadVerifyModel>(c => c.GetHistory(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadListModel ListDataloads(ListDataloadsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadListModel>(c => c.ListDataloads(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadFileListModel ListFiles()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadFileListModel>(c => c.ListFiles());
            result.VerifySuccess();
            return result;
        }

        public static DataloadVerifyModel LoadDataload(CreateDataloadEventAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadVerifyModel>(c => c.LoadDataload(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadNewAccountsModel NewAccounts(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadNewAccountsModel>(c => c.NewAccounts(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadPropertyTypeBaseTaxDifferencesModel PropertyTypeBaseTaxDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadPropertyTypeBaseTaxDifferencesModel>(c => c.PropertyTypeBaseTaxDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadPropertyTypeBaseTaxDifferencesModel PropertyTypeBaseTaxIncreases(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadPropertyTypeBaseTaxDifferencesModel>(c => c.PropertyTypeBaseTaxIncreases(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadPropertyTypeLegalDescriptionDifferencesModel PropertyTypeLegalDescriptionDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadPropertyTypeLegalDescriptionDifferencesModel>(c => c.PropertyTypeLegalDescriptionDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadPropertyTypeOwnerDifferencesModel PropertyTypeOwnerDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadPropertyTypeOwnerDifferencesModel>(c => c.PropertyTypeOwnerDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadVerifyModel Purge(PurgeDataloadAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadVerifyModel>(c => c.Purge(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadVerifyModel PutOnline(PutDataloadOnlineAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadVerifyModel>(c => c.PutOnline(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel ReVerify(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.ReVerify(id));
            result.VerifySuccess();
            return result;
        }

        public static Alert Save(UpdateDataloadAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.Save(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert SendNotification(DataloadVerifyModel model)
        {
            var request = model.MapToRequest<SendDataloadNotificationAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.SendNotification(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadSubjurisdictionBaseTaxDifferencesModel SubjurisdictionBaseTaxDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadSubjurisdictionBaseTaxDifferencesModel>(c => c.SubjurisdictionBaseTaxDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadSubjurisdictionBaseTaxDifferencesModel SubjurisdictionBaseTaxIncreases(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadSubjurisdictionBaseTaxDifferencesModel>(c => c.SubjurisdictionBaseTaxIncreases(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadSubjurisdictionLegalDescriptionDifferencesModel SubjurisdictionLegalDescriptionDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadSubjurisdictionLegalDescriptionDifferencesModel>(c => c.SubjurisdictionLegalDescriptionDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadPropertyTypeOwnerDifferencesModel SubjurisdictionOwnerDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadPropertyTypeOwnerDifferencesModel>(c => c.SubjurisdictionOwnerDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadTaxYearBaseTaxDifferencesModel TaxYearBaseTaxDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadTaxYearBaseTaxDifferencesModel>(c => c.TaxYearBaseTaxDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadTaxYearBaseTaxDifferencesModel TaxYearBaseTaxIncreases(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadTaxYearBaseTaxDifferencesModel>(c => c.TaxYearBaseTaxIncreases(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadTaxYearLegalDescriptionDifferencesModel TaxYearLegalDescriptionDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadTaxYearLegalDescriptionDifferencesModel>(c => c.TaxYearLegalDescriptionDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadTaxYearOwnerDifferencesModel TaxYearOwnerDifferences(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadTaxYearOwnerDifferencesModel>(c => c.TaxYearOwnerDifferences(id));
            result.VerifySuccess();
            return result;
        }

        public static VerifyResultModel Verify(string id)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, VerifyResultModel>(c => c.Verify(id));
            result.VerifySuccess();
            return result;
        }

        public static DataloadTrueAutomationVerifyModel VerifyTrueAutomation(VerifyTrueAutomationDataloadAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadTrueAutomationVerifyModel>(c => c.VerifyTrueAutomation(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateTrueAutomationCodes(UpdateTrueAutomationDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateTrueAutomationCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromTrueAutomation(CreateMapoutFromTrueAutomationActionAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromTrueAutomation(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadGdsVerifyModel VerifyGds(DataloadGdsVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadGdsVerifyModel>(c => c.VerifyGds(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateGdsCodes(UpdateGdsDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateGdsCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromGds(CreateMapoutFromGdsAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromGds(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadSouthwestDataVerifyModel VerifySouthwestData(DataloadSouthwestDataVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadSouthwestDataVerifyModel>(c => c.VerifySouthwestData(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateSouthwestDataCodes(UpdateSouthwestDataDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateSouthwestDataCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromSouthwestData(CreateMapoutFromSouthwestDataAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromSouthwestData(request));
            result.VerifySuccess();
            return result;
        }

        public static Alert ArchiveFiles(ArchiveDataloadsModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.ArchiveFiles(model));
            result.VerifySuccess();
            return result;
        }

        public static DataloadTheSoftwareGroupVerifyModel VerifyTheSoftwareGroup(DataloadTheSoftwareGroupVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadTheSoftwareGroupVerifyModel>(c => c.VerifyTheSoftwareGroup(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert VerifyTheSoftwareGroupSplitAccountsFile(DataloadTheSoftwareGroupVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.VerifyTheSoftwareGroupSplitAccountsFile(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateTheSoftwareGroupCodes(UpdateTheSoftwareGroupDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateTheSoftwareGroupCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromTheSoftwareGroup(CreateMapoutFromTheSoftwareGroupAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromTheSoftwareGroup(request));
            result.VerifySuccess();
            return result;
        }

        public static DropDownListModel GetTheSoftwareGroupSplitAccountsFileList(DataloadTheSoftwareGroupVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DropDownListModel>(c => c.GetTheSoftwareGroupSplitAccountsFileList(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateTheSoftwareGroupSplits(DataloadTheSoftwareGroupVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.GenerateTheSoftwareGroupSplits(model));
            result.VerifySuccess();
            return result;
        }

        public static DataloadCapitalAppraisalGroupVerifyModel VerifyCapitalAppraisalGroup(DataloadCapitalAppraisalGroupVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadCapitalAppraisalGroupVerifyModel>(c => c.VerifyCapitalAppraisalGroup(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateCapitalAppraisalGroupCodes(UpdateCapitalAppraisalGroupDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateCapitalAppraisalGroupCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromCapitalAppraisalGroup(CreateMapoutFromCapitalAppraisalGroupAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromCapitalAppraisalGroup(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadAct1VerifyModel VerifyAct1(DataloadCapitalAppraisalGroupVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadAct1VerifyModel>(c => c.VerifyAct1(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateAct1Codes(UpdateAct1DataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateAct1Codes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromAct1(CreateMapoutFromAct1Angular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromAct1(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadPAndAVerifyModel VerifyPAndA(DataloadAct1VerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadPAndAVerifyModel>(c => c.VerifyPAndA(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdatePAndACodes(UpdatePAndADataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdatePAndACodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromPAndA(CreateMapoutFromPAndAAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromPAndA(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadNetDataVerifyModel VerifyNetData(DataloadNetDataVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadNetDataVerifyModel>(c => c.VerifyNetData(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateNetDataCodes(UpdateNetDataDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateNetDataCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromNetData(CreateMapoutFromNetDataAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromNetData(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadSpindleMediaVerifyModel VerifySpindleMedia(DataloadSpindleMediaVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadSpindleMediaVerifyModel>(c => c.VerifySpindleMedia(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateSpindleMediaCodes(UpdateSpindleMediaDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateSpindleMediaCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromSpindleMedia(CreateMapoutFromSpindleMediaAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromSpindleMedia(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadMagnaVerifyModel VerifyMagna(DataloadSpindleMediaVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadMagnaVerifyModel>(c => c.VerifyMagna(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateMagnaCodes(UpdateMagnaDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateMagnaCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromMagna(CreateMapoutFromMagnaAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromMagna(request));
            result.VerifySuccess();
            return result;
        }

        public static DataloadMavsiVerifyModel VerifyMavsi(DataloadMavsiVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DataloadMavsiVerifyModel>(c => c.VerifyMavsi(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert UpdateMavsiCodes(UpdateMavsiDataloadConversionCodesAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.UpdateMavsiCodes(request));
            result.VerifySuccess();
            return result;
        }

        public static PreVerifyModel CreateMapoutFromMavsi(CreateMapoutFromMavsiAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, PreVerifyModel>(c => c.CreateMapoutFromMavsi(request));
            result.VerifySuccess();
            return result;
        }

        public static DropDownListModel GetSpindleMediaSplitAccountsFileList(DataloadSpindleMediaVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, DropDownListModel>(c => c.GetSpindleMediaSplitAccountsFileList(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert GenerateSpindleMediaSplits(DataloadSpindleMediaVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.GenerateSpindleMediaSplits(model));
            result.VerifySuccess();
            return result;
        }

        public static Alert VerifySpindleMediaSplitAccountsFile(DataloadSpindleMediaVerifyModel model)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<DataloadController, Alert>(c => c.VerifySpindleMediaSplitAccountsFile(model));
            result.VerifySuccess();
            return result;
        }
    }
}
