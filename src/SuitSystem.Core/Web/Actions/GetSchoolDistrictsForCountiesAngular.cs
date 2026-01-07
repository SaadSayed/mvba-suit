using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSchoolDistrictsForCountiesAngular : RequestHandler<GetSchoolDistrictsForCountiesAngular.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSchoolDistrictsForCountiesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MultiSelectModel Get(Request request)
        {
            var countyKeys = request.County.SelectedValues.Select(x => x.Key).ToHashSet();
            var schoolDistricts = _mediator.GetAllSchoolDistricts()
                .Where(x => countyKeys.Contains(x.County.Key)).OrderBy(x => x.Name)
                .Select(x => new KeyValue(x.Id, x.Name + " (" + x.Number + ")"))
                .ToList();
            var selectedSchoolDistricts = request.SchoolDistrict.SelectedValues.Select(y => y.Id).ToHashSet();

            return new MultiSelectModel
            {
                Values = schoolDistricts,
                SelectedValues = schoolDistricts.Where(x => selectedSchoolDistricts.Contains(x.Id)).ToList()
            };
        }

        protected override MultiSelectModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new MultiSelectModel
                {
                    Alert = alert
                };
            }
            return Get(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public MultiSelectRequestModelHavingSelectedValuesWithKey County { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull, NotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId SchoolDistrict { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
        }
    }
}