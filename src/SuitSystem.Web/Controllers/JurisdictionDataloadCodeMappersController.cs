using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Dataload;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class JurisdictionDataloadCodeMappersController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public JurisdictionDataloadCodeMappersController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("list jurisdiction dataload mapping codes", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id, string referrerId)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListJurisdictionDataloadMapperCodesAngular.Request(id, referrerId)).Result,
                    "list jurisdiction dataload mapping codes for jurisdiction " + id + " and software type " + referrerId),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("map jurisdiction code type list for jurisdiction", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult MappingCodeTypeList(string id, string referrerId, string otherId)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListJurisdictionDataloadMapperCodesAngular.Request(id, referrerId, otherId)).Result,
                    "map jurisdiction code type list for jurisdiction " + id + " software type " + referrerId + " code " + otherId),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("save jurisdiction dataload mapping code", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Save(CreateJurisdictionDataloadMapperCodeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save jurisdiction dataload mapping code for jurisdiction " + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("update jurisdiction dataload mapping code", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Update(UpdateJurisdictionDataloadMapperCodeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction dataload mapping code for jurisdiction " + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("update jurisdiction dataload their mapping code", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateTheirCode(UpdateJurisdictionDataloadTheirCodeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update jurisdiction dataload mapping code for jurisdiction dataload code " + request.JurisdictionDataloadCodeKey));
        }

        [RequiresPermissionToChangeLookupDataFor("delete jurisdiction dataload mapping codes", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult DeleteMultiple(DeleteMultipleJurisdictionDataloadMapperCodeAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple jurisdiction dataload mapping codes for " + request.Id));
        }
    }
}