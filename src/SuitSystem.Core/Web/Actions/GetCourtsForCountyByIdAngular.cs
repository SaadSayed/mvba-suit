using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetCourtsForCountyByIdAngular : RequestHandler<GetCourtsForCountyByIdAngular.Request, CourtsForCountyResultModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCourtsForCountyByIdAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static CourtsForCountyResultModel Get(County county, string requestSelectedCourtType)
        {
            Func<StateCourt, bool> whereCourtTypeClause = x => false;
            if (!string.IsNullOrEmpty(requestSelectedCourtType))
            {
                var courtType = CourtType.GetFor(requestSelectedCourtType); // checked
                whereCourtTypeClause = x => x.CourtType == courtType;
            }

            var result = new CourtsForCountyResultModel
            {
                CourtNumber = new DropDownListModel
                {
                    SelectedValue = new KeyValue(),
                    Values = GetCourts(county, whereCourtTypeClause),
                    UseId = true
                }
            };

            return result;
        }

        private static List<KeyValue> GetCourts(County county, Func<StateCourt, bool> whereCourtTypeClause)
        {
            return county.Courts
                .Where(whereCourtTypeClause)
                .WhereActiveOrInUse()
                .Where(x => x.ShouldShowOnNonCourtListOrEditPage())
                .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer())
                .Select(x => new KeyValue(x.Id, x.CourtNumber))
                .ToList();
        }

        protected override CourtsForCountyResultModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CourtsForCountyResultModel
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.SelectedCountyId); // checked
            return Get(county, request.SelectedCourtType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CourtsForCountyResultModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string SelectedCountyId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(CourtType))]
            public string SelectedCourtType { get; set; }
        }
    }
}