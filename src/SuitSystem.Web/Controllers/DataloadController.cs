using System.Linq;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;
using SuitSystem.Web.Controllers.Actions.Dataload;

namespace SuitSystem.Web.Controllers
{
    public class DataloadController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DataloadController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadNewAccountsList()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateNewAccountsListAngular.NewAccountList, "new dataload accounts")).Result,
                "download new dataload accounts list");
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetDataloadAngular.Request(id)).Result,
                    "edit dataload event " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult EditIncludeFilteredLogEntries(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetDataloadAngular.Request(id, false)).Result,
                    "edit dataload event " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult GenerateNewAccountsList(GenerateNewAccountsListAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate new dataload accounts list for " + request.FileName));
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetHistory(GetDataloadByKeyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    ""),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListDataloads(ListDataloadsAngular.Request item)
        {
            return AsJson(TryCatch(() => _mediator.Send(item).Result,
                    "list dataloads"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListFiles()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListDataloadFilesAngular.Request()).Result,
                    "list dataload files"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult LoadDataload(CreateDataloadEventAngular.Request request)
        {
            request.Log = request.Log.Where(x => x.Status != ProcessRunStatus.Running.Description).ToList();
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "load dataload from " + request.FileName),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult NewAccounts(string id)
        {
            var fileName = id;
            return AsJson(TryCatch(() => _mediator.Send(new GetDataloadFileNewAccountsAngular.Request(fileName)).Result,
                    "get new accounts for " + fileName),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult PropertyTypeBaseTaxDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var propertyTypeCode = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetPropertyTypeBaseTaxDifferencesAngular.Request(fileName, propertyTypeCode, false)).Result,
                    "get dataload base tax differences for " + fileName + " property type " + propertyTypeCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult PropertyTypeBaseTaxIncreases(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var propertyTypeCode = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetPropertyTypeBaseTaxDifferencesAngular.Request(fileName, propertyTypeCode, true)).Result,
                    "get dataload base tax differences for " + fileName + " property type " + propertyTypeCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult PropertyTypeLegalDescriptionDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var propertyTypeCode = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetPropertyTypeLegalDescriptionDifferencesAngular.Request(fileName, propertyTypeCode)).Result,
                    "get dataload legal description differences for " + fileName + " property type " + propertyTypeCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult PropertyTypeOwnerDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var propertyTypeCode = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetPropertyTypeOwnerDifferencesAngular.Request(fileName, propertyTypeCode)).Result,
                    "get dataload owner differences for " + fileName + " property type " + propertyTypeCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Purge(PurgeDataloadAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "purge dataload " + request.DataloadEventKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PutOnline(PutDataloadOnlineAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "put dataload online " + request.DataloadEventKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ReVerify(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ReVerifyAngular.Request(id)).Result,
                    "re-verify dataload" + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(UpdateDataloadAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update dataload" + request.DataloadEventKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult SendNotification(SendDataloadNotificationAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "send dataload notification for event"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult SubjurisdictionBaseTaxDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var subjurisdictionCode = parts[1].Replace("_AMP_", "&");
            return AsJson(TryCatch(() => _mediator.Send(new GetSubjurisdictionBaseTaxDifferencesAngular.Request(fileName, subjurisdictionCode, false)).Result,
                    "get dataload base tax differences for " + fileName + " subjurisdiction " + subjurisdictionCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult SubjurisdictionBaseTaxIncreases(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var subjurisdictionCode = parts[1].Replace("_AMP_", "&");
            return AsJson(TryCatch(() => _mediator.Send(new GetSubjurisdictionBaseTaxDifferencesAngular.Request(fileName, subjurisdictionCode, true)).Result,
                    "get dataload base tax differences for " + fileName + " subjurisdiction " + subjurisdictionCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult SubjurisdictionLegalDescriptionDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var subjurisdictionCode = parts[1].Replace("_AMP_", "&");
            return AsJson(TryCatch(() => _mediator.Send(new GetSubjurisdictionLegalDescriptionDifferences.Request(fileName, subjurisdictionCode)).Result,
                    "get dataload legal description differences for " + fileName + " subjurisdiction " + subjurisdictionCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult SubjurisdictionOwnerDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var subjurisdictionCode = parts[1].Replace("_AMP_", "&");
            return AsJson(TryCatch(() => _mediator.Send(new GetSubjurisdictionOwnerDifferencesAngular.Request(fileName, subjurisdictionCode)).Result,
                    "get dataload owner differences for " + fileName + " subjurisdiction " + subjurisdictionCode),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult TaxYearBaseTaxDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var taxYear = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetTaxYearBaseTaxDifferencesAngular.Request(fileName, taxYear, false)).Result,
                    "get dataload base tax differences for " + fileName + " tax year " + taxYear),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult TaxYearBaseTaxIncreases(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var taxYear = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetTaxYearBaseTaxDifferencesAngular.Request(fileName, taxYear, true)).Result,
                    "get dataload base tax differences for " + fileName + " tax year " + taxYear),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult TaxYearLegalDescriptionDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var taxYear = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetTaxYearLegalDescriptionDifferencesAngular.Request(fileName, taxYear)).Result,
                    "get dataload legal description differences for " + fileName + " tax year " + taxYear),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult TaxYearOwnerDifferences(string id)
        {
            var parts = id.Split('|');
            var fileName = parts[0];
            var taxYear = parts[1];
            return AsJson(TryCatch(() => _mediator.Send(new GetTaxYearOwnerDifferencesAngular.Request(fileName, taxYear)).Result,
                    "get dataload owner differences for " + fileName + " tax year " + taxYear),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Verify(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new VerifyAngular.Request(id)).Result,
                    "verify dataload " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyTrueAutomation(VerifyTrueAutomationDataloadAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "verify " + ClientSoftwareType.TrueAutomation.Description + " dataload " + request.FileName),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateTrueAutomationCodes(UpdateTrueAutomationDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update " + ClientSoftwareType.TrueAutomation.Description + " codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromTrueAutomation(CreateMapoutFromTrueAutomationActionAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert " + ClientSoftwareType.TrueAutomation.Description + " to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyMavsi(DataloadMavsiVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyMavsiDataloadAngular.Request(model.FileName, model.SecondaryFile?.SelectedValue?.Key, model.Jurisdiction.SelectedValue?.Key, model.MaxTaxYearWanted)).Result;
                        return result;
                    },
                    "verify " + ClientSoftwareType.Mavsi.Description + " dataload " + model.FileName),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateMavsiCodes(UpdateMavsiDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update " + ClientSoftwareType.Mavsi.Description + " codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromMavsi(CreateMapoutFromMavsiAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert " + ClientSoftwareType.Mavsi.Description + " to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyGds(DataloadGdsVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyGdsDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted)).Result;
                        return result;
                    },
                    "verify " + ClientSoftwareType.Gds.Description + " dataload " + model.Jurisdiction?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateGdsCodes(UpdateGdsDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update " + ClientSoftwareType.Gds.Description + " codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromGds(CreateMapoutFromGdsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert " + ClientSoftwareType.Gds.Description + " to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifySouthwestData(DataloadSouthwestDataVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifySouthwestDataDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted, model.MapYear9999To?.SelectedValue?.Key)).Result;
                        return result;
                    },
                    "verify Southwest Data dataload " + model.FileName),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateSouthwestDataCodes(UpdateSouthwestDataDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update Southwest Data codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromSouthwestData(CreateMapoutFromSouthwestDataAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert Southwest Data to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ArchiveFiles(ArchiveDataloadsModel model)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ArchiveMultipleDataloadFilesAngular.Request(model.Items.Select(x => x.Name).ToList(), true)).Result,
                    "archive dataload files"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyTheSoftwareGroup(DataloadTheSoftwareGroupVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyTheSoftwareGroupDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted, model.SplitAccountsFile?.SelectedValue?.Key)).Result;
                        return result;
                    },
                    "verify The Software Group dataload " + model.FileName),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyTheSoftwareGroupSplitAccountsFile(DataloadTheSoftwareGroupVerifyModel model)
        {
            return AsJson(TryCatch(() => _mediator.Send(new VerifyTheSoftwareGroupSplitAccountsFileAngular.Request(model.SplitAccountsFile)).Result,
                    "verify The Software Group split accounts file " + model.SplitAccountsFile?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateTheSoftwareGroupCodes(UpdateTheSoftwareGroupDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update The Software Group codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromTheSoftwareGroup(CreateMapoutFromTheSoftwareGroupAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert The Software Group to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetTheSoftwareGroupSplitAccountsFileList(DataloadTheSoftwareGroupVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new GetTheSoftwareGroupSplitAccountsFileDropDownListAngular.Request(model.SplitAccountsFile?.SelectedValue?.Key)).Result;
                        return result;
                    },
                    "get split accounts file list"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateTheSoftwareGroupSplits(DataloadTheSoftwareGroupVerifyModel model)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSplitAccountsFileForTheSoftwareGroupAngular.Request(model.FileName, model.JurisdictionKey)).Result,
                "Generate account splits file for jurisdiction " + model.Jurisdiction.SelectedValue?.Value));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadTheSoftwareGroupSplits()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateSplitAccountsFileForTheSoftwareGroupAngular.SessionKey, "Split Account Export")).Result,
                "download split account export");
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyCapitalAppraisalGroup(DataloadCapitalAppraisalGroupVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyCapitalAppraisalGroupDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted)).Result;
                        return result;
                    },
                    "verify Capital Appraisal Group dataload " + model.Jurisdiction?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateCapitalAppraisalGroupCodes(UpdateCapitalAppraisalGroupDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update Capital Appraisal Group codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromCapitalAppraisalGroup(CreateMapoutFromCapitalAppraisalGroupAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert Capital Appraisal Group to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyAct1(DataloadCapitalAppraisalGroupVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyAct1DataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted)).Result;
                        return result;
                    },
                    "verify ACT1 dataload " + model.Jurisdiction?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateAct1Codes(UpdateAct1DataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update ACT1 codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromAct1(CreateMapoutFromAct1Angular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert ACT1 to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyPAndA(DataloadAct1VerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyPAndADataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted)).Result;
                        return result;
                    },
                    "verify P&A dataload " + model.Jurisdiction?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdatePAndACodes(UpdatePAndADataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update P&A codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromPAndA(CreateMapoutFromPAndAAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert P&A to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyNetData(DataloadNetDataVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyNetDataDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted)).Result;
                        return result;
                    },
                    "verify NetData dataload " + model.Jurisdiction?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateNetDataCodes(UpdateNetDataDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update NetData codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromNetData(CreateMapoutFromNetDataAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert NetData to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifySpindleMedia(DataloadSpindleMediaVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifySpindleMediaDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted, model.SplitAccountsFile?.SelectedValue?.Key)).Result;
                        return result;
                    },
                    "verify SpindleMedia dataload " + model.Jurisdiction?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }


        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSpindleMediaSplitAccountsFileList(DataloadSpindleMediaVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new GetSpindleMediaSplitAccountsFileDropDownListAngular.Request(model.SplitAccountsFile?.SelectedValue?.Key)).Result;
                        return result;
                    },
                    "get SpindleMedia split accounts file list"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSpindleMediaSplits(DataloadSpindleMediaVerifyModel model)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSplitAccountsFileForSpindleMediaAngular.Request(model.FileName, model.JurisdictionKey)).Result,
                "Generate SpindleMedia account splits file for jurisdiction " + model.Jurisdiction.SelectedValue?.Value));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadSpindleMediaSplits()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateSplitAccountsFileForSpindleMediaAngular.SessionKey, "Split Account Export")).Result,
                "download SpindleMedia split account export");
        }



        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifySpindleMediaSplitAccountsFile(DataloadSpindleMediaVerifyModel model)
        {
            return AsJson(TryCatch(() => _mediator.Send(new VerifySpindleMediaSplitAccountsFileAngular.Request(model.SplitAccountsFile)).Result,
                    "verify SpindleMedia split accounts file " + model.SplitAccountsFile?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateSpindleMediaCodes(UpdateSpindleMediaDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update SpindleMedia codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromSpindleMedia(CreateMapoutFromSpindleMediaAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert SpindleMedia to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult VerifyMagna(DataloadSpindleMediaVerifyModel model)
        {
            return AsJson(TryCatch(() =>
                    {
                        var result = _mediator.Send(new VerifyMagnaDataloadAngular.Request(model.FileName, model.Jurisdiction?.SelectedValue?.Key, model.MaxTaxYearWanted)).Result;
                        return result;
                    },
                    "verify Magna dataload " + model.Jurisdiction?.SelectedValue?.Key),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateMagnaCodes(UpdateMagnaDataloadConversionCodesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "update Magna codes for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult CreateMapoutFromMagna(CreateMapoutFromMagnaAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                    "convert Magna to mapout for " + request.JurisdictionKey),
                JsonRequestBehavior.AllowGet);
        }
    }
}