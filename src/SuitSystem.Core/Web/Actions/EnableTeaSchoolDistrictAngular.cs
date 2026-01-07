using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class EnableTeaSchoolDistrictAngular : RequestHandler<EnableTeaSchoolDistrictAngular.Request, TeaReportModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EnableTeaSchoolDistrictAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TeaReportModel Enable(SchoolDistrict schoolDistrict)
        {
            schoolDistrict.Inactive = false;
            var alert = _mediator.SaveToSqlServer(schoolDistrict);
            var result = new TeaReportModel();
            if (alert.IsSuccess())
            {
                result.Inactive = schoolDistrict.Inactive;
            }

            result.Alert = alert.ToAlert("School District was successfully enabled");
            return result;
        }

        protected override TeaReportModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new TeaReportModel
                {
                    Alert = alert
                };
            }
            var schoolDistrict = _mediator.TryGetSchoolDistrict(request.SchoolDistrict.Id);
            if (schoolDistrict is null)
            {
                return new TeaReportModel
                {
                    Alert = Alert.GetIdInvalidForTypeAlert<SchoolDistrict>(request.SchoolDistrict.Id.ToString())
                };
            }
            return Enable(schoolDistrict);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TeaReportModel>
        {
            [TsNotNull, NotNull]
            public SelectedValueWithId SchoolDistrict { get; set; } = new SelectedValueWithId();
        }
    }
}