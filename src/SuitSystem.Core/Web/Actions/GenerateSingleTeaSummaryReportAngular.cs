using System.Collections.Generic;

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
    public sealed class GenerateSingleTeaSummaryReportAngular : RequestHandler<GenerateSingleTeaSummaryReportAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateSingleTeaSummaryReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Request request)
        {
            return _mediator.Send(new GenerateTeaSummaryReportAngular.Request
            {
                SchoolDistrict = new MultiSelectRequestModelHavingSelectedValuesWithId
                {
                    SelectedValues = new List<SelectedValueWithId>
                    {
                        new SelectedValueWithId { Id = request.SchoolDistrict.Id }
                    }
                },
                Year = request.Year // checked
            }).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var schoolDistrict = _mediator.TryGetSchoolDistrict(request.SchoolDistrict.Id);
            if (schoolDistrict is null)
            {
                return Alert.GetIdInvalidForTypeAlert<SchoolDistrict>(request.SchoolDistrict.Id.ToString());
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public SelectedValueWithId SchoolDistrict { get; set; } = new SelectedValueWithId();
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string Year { get; set; } = "";
        }
    }
}