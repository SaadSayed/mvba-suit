using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class ListsController : MvbaControllerBase
    {
        private readonly IMediator _mediator;

        /// <summary>
        /// -------------------------------- alphabetical please
        /// </summary>
        /// <param name="mediator"></param>
        /// <param name="unitOfWork"></param>
        [System.Diagnostics.DebuggerStepThrough]
        public ListsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBankruptcyAssetTypes()
        {
            return AsReactJson(_mediator.Send(new GetBankruptcyAssetTypes.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBankruptcyChapterTypes()
        {
            return AsReactJson(_mediator.Send(new GetBankruptcyChapterTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBankruptcyCourtDistrictsForState(string id) // has to be named 'id'
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyCourtDistrictsForStateReact.Request(id)).Result,
                "get bankruptcy court districts for state " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBankruptcyCourtDivisionsForStateAndDistrict(GetBankruptcyCourtDivisionsForStateAndDistrictReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "get bankruptcy court divisions for state " + request.StateKey + " and district " + (request.CourtDistrictKey ?? "")));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBankruptcyFileTypes()
        {
            return AsReactJson(_mediator.Send(new GetBankruptcyFileTypesReact.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBankruptcyStatusTypes()
        {
            return AsReactJson(_mediator.Send(new GetBankruptcyStatusTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBaseTaxTypes()
        {
            return AsReactJson(_mediator.Send(new GetBaseTaxTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetClerkTypes()
        {
            return AsReactJson(_mediator.Send(new GetClerkTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetClientSoftwareTypes()
        {
            return AsReactJson(_mediator.Send(new GetClientSoftwareTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCoPlaintiffTypes()
        {
            return AsReactJson(_mediator.Send(new GetCoPlaintiffTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCounties()
        {
            return AsReactJson(_mediator.Send(new GetCountiesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCountiesThatHaveCourts()
        {
            return AsReactJson(_mediator.Send(new GetCountiesThatHaveCourtsListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCountries()
        {
            return AsReactJson(_mediator.Send(new GetCountriesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtesyTitleTypes()
        {
            return AsReactJson(_mediator.Send(new GetCourtesyTitleTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtsForCounty(GetCourtsForCountyListModel.Request request)
        {
            return AsReactJson(_mediator.Send(request).Result);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCourtTypes()
        {
            return AsReactJson(_mediator.Send(new GetCourtTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCurrentUserActualPermissions()
        {
            return AsReactJson(_mediator.Send(new GetCurrentUserActualPermissionsListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCurrentUserBatches()
        {
            return AsReactJson(_mediator.Send(new GetCurrentUserBatchesOrderedByCreateDateDescendingListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCurrentUserEffectivePermissions()
        {
            return AsReactJson(_mediator.Send(new GetCurrentUserEffectivePermissionsListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCurrentUserSettings()
        {
            return AsReactJson(_mediator.Send(new GetCurrentUserSettings.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCurrentUserWorkingSets()
        {
            return AsReactJson(_mediator.Send(new GetCurrentUserWorkingSetsListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDataloadsForJurisdiction(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetDataloadsForJurisdictionListModel.Request(id)).Result,
                "get dataloads for jurisdiction " + id), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDefendantCapacities()
        {
            return AsReactJson(_mediator.Send(new GetDefendantCapacitiesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetBusinessStatusTypes()
        {
            return AsReactJson(_mediator.Send(new GetBusinessStatusTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetDefendantTypes()
        {
            return AsReactJson(_mediator.Send(new GetDefendantTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetEFilingApiOptions()
        {
            return AsReactJson(_mediator.Send(new GetEFilingApiOptionsListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetEFileTexasFilingTypes()
        {
            return AsReactJson(_mediator.Send(new GetEFileTexasFilingTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetEFileTexasPaymentAccounts()
        {
            return AsReactJson(_mediator.Send(new GetEFileTexasPaymentAccountsListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetGenders()
        {
            return AsReactJson(_mediator.Send(new GetGendersListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetHolds()
        {
            return AsReactJson(_mediator.Send(new GetHoldsListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetInterestCalcTypes()
        {
            return AsReactJson(_mediator.Send(new GetInterestCalcTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetJurisdictions()
        {
            return AsReactJson(_mediator.Send(new GetJurisdictionsListReact.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetJurisdictionEntityTypes()
        {
            return AsReactJson(_mediator.Send(new GetJurisdictionEntityTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetLawOfficerTypes()
        {
            return AsReactJson(_mediator.Send(new GetLawOfficerTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetLetterPhoneNumberTypes()
        {
            return AsReactJson(_mediator.Send(new GetLetterPhoneNumberTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetMassMailFileFormats()
        {
            return AsReactJson(_mediator.Send(new GetMassMailFileFormatListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetMassMailRunTypes()
        {
            return AsReactJson(_mediator.Send(new GetMassMailRunTypeListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetMassMailTaxTypes()
        {
            return AsReactJson(_mediator.Send(new GetMassMailTaxTypeListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetOffices()
        {
            return AsReactJson(_mediator.Send(new GetOfficesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetOfficeTypes()
        {
            return AsReactJson(_mediator.Send(new GetOfficeTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetPaymentAddressTypes()
        {
            return AsReactJson(_mediator.Send(new GetPaymentAddressTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetPropertyTypes()
        {
            return AsReactJson(_mediator.Send(new GetPropertyAccountTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSaleSearchHelp()
        {
            return AsReactJson(_mediator.Send(new GetSaleSearchHelpStringListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetScheduleDisplayTypes()
        {
            return AsReactJson(_mediator.Send(new GetScheduleDisplayTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSecretaryOfStateTypes()
        {
            return AsReactJson(_mediator.Send(new GetSecretaryOfStateTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetServiceOfficers()
        {
            return AsReactJson(_mediator.Send(new GetServiceOfficersListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetServicePartyTypes()
        {
            return AsReactJson(_mediator.Send(new GetServicePartyTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetServiceTypes()
        {
            return AsReactJson(_mediator.Send(new GetServiceTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSettingSearchHelp()
        {
            return AsReactJson(_mediator.Send(new GetSettingSearchHelpStringListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSettingLocationTypes()
        {
            return AsReactJson(_mediator.Send(new GetSettingLocationTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSettingTypes()
        {
            return AsReactJson(_mediator.Send(new GetSettingTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetStateListForCountry(string id)
        {
            return AsReactJson(_mediator.Send(new GetStateListForCountryListModel.Request { CountryKey = id }).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSubjurisdictionsForJurisdiction(string id)
        {
            return AsReactJson(_mediator.Send(new GetSubjurisdictionsForJurisdictionListModel.Request(id)).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSuitTypes()
        {
            return AsReactJson(_mediator.Send(new GetSuitTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetSystemSettings()
        {
            return AsReactJson(_mediator.Send(new GetSystemSettings.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetTaxCalculationRoundingTypes()
        {
            return AsReactJson(_mediator.Send(new GetTaxCalcRoundingTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetTaxYearFilterTypes()
        {
            return AsReactJson(_mediator.Send(new GetTaxYearFilterTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetWorkingSetTypes()
        {
            return AsReactJson(_mediator.Send(new GetWorkingSetTypesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetWorkOrderStatuses()
        {
            return AsReactJson(_mediator.Send(new GetWorkOrderStatusesListModel.Request()).Result, JsonRequestBehavior.AllowGet);
        }
    }
}