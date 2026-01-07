using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CountiesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CountiesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("edit county courts configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ConfigureCourts(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetConfigureCourtsForCountyAngular.Request(id)).Result,
                    "configure courts for county " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("list jurisdictions", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListJurisdictions(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListJurisdictionsForCountyAngular.Request(id)).Result,
                    "list jurisdictions " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("edit county info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetCountyAngular.Request(id)).Result,
                    "edit county " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("edit E-Filing config info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult EditEFilingConfig(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetEFilingConfigAngular.Request(id)).Result,
                    "edit county " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListCountiesAngular.Request()).Result,
                    "list counties"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("update county", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateCountyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update county " + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("update county", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RefreshCodesForCounty(RefreshEfileTexasCodesForCountyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "clear code cache for county " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCounties()
        {
            return Json(_mediator.Send(new GetAllCountyNamesOrderedByNameAngular.Request()).Result,
                JsonRequestBehavior.AllowGet);
        }
    }
}