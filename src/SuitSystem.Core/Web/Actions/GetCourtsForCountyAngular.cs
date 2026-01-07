using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetCourtsForCountyAngular : RequestHandler<GetCourtsForCountyAngular.Request, CourtsForCountyByIdModel>
    {
        private readonly IDropDownListValueService _dropDownListValueService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCourtsForCountyAngular(
            IMediator mediator,
            IDropDownListValueService dropDownListValueService)
        {
            _mediator = mediator;
            _dropDownListValueService = dropDownListValueService;
        }

        private CourtsForCountyByIdModel Get([CanBeNull] County county)
        {
            if (!(county is null))
            {
                return new CourtsForCountyByIdModel
                {
                    CourtNumber = new DropDownListModel
                    {
                        Values = county.Courts
                            .WhereActiveOrInUse()
                            .Where(x => x.ShouldShowOnNonCourtListOrEditPage())
                            .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer())
                            .Select(x => new KeyValue(x.Id, x.CourtNumber))
                            .ToList()
                    }
                };
            }

            return new CourtsForCountyByIdModel
            {
                CourtNumber = new DropDownListModel
                {
                    Values = _dropDownListValueService.GetStateCourtsForDropDownListOrderedByCourtNumber().Select(x => new KeyValue(x.Id, x.Key, x.CourtNumber)).ToList()
                }
            };
        }

        protected override CourtsForCountyByIdModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CourtsForCountyByIdModel
                {
                    Alert = alert
                };
            }

            County selectedCounty = null;
            if (!(request.SelectedCountyId is null))
            {
                var county = _mediator.GetCounty(request.SelectedCountyId); // checked
                selectedCounty = county;
            }
            return Get(selectedCounty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CourtsForCountyByIdModel>
        {
            [TsNull, CanBeNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string SelectedCountyId { get; set; }
        }
    }
}