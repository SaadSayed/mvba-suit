using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

using TeaReportModel = SuitSystem.Core.Web.Models.JSON.TeaReportModel;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class DisableTeaSchoolDistrictAngular : RequestHandler<DisableTeaSchoolDistrictAngular.Request, TeaReportModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DisableTeaSchoolDistrictAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TeaReportModel Disable(SchoolDistrict schoolDistrict)
        {
            schoolDistrict.Inactive = true;
            var alert = _mediator.SaveToSqlServer(schoolDistrict);
            var result = new TeaReportModel();
            if (alert.IsSuccess())
            {
                result.Inactive = schoolDistrict.Inactive;
            }

            result.Alert = alert.ToAlert("School District was successfully disabled");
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
            return Disable(schoolDistrict);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TeaReportModel>
        {
            [TsNotNull, NotNull]
            public SelectedValueWithId SchoolDistrict { get; set; } = new SelectedValueWithId();
        }
    }
}