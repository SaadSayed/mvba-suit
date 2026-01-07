using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToTeaReportRequest : RequestHandler<ConvertToTeaReportRequest.Request, TeaReportRequest>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToTeaReportRequest(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TeaReportRequest Convert(Request request)
        {
            var result = new TeaReportRequest
            {
                Year = request.Year
            };
            foreach (var key in request.County.SelectedValues.Select(x => x.Key))
            {
                result.Counties.Add(_mediator.Send(new TryGetCountyByKey.Request(key)).Result);
            }

            foreach (var id in request.SchoolDistrict.SelectedValues.Select(x => x.Id))
            {
                result.SchoolDistricts.Add(_mediator.GetSchoolDistrict(id));
            }

            return result;
        }

        protected override TeaReportRequest Handle(Request request)
        {
            return Convert(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TeaReportRequest>
        {
            public Request(MultiSelectRequestModelHavingSelectedValuesWithKey county, MultiSelectRequestModelHavingSelectedValuesWithId schoolDistrict, int? year)
            {
                County = county;
                SchoolDistrict = schoolDistrict;
                Year = year;
            }

            public MultiSelectRequestModelHavingSelectedValuesWithKey County { get; set; }
            public MultiSelectRequestModelHavingSelectedValuesWithId SchoolDistrict { get; set; }
            public int? Year { get; set; }
        }
    }
}