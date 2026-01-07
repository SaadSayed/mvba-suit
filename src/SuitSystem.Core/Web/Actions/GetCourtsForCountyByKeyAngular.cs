using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetCourtsForCountyByKeyAngular : RequestHandler<GetCourtsForCountyByKeyAngular.Request, CourtsForCountyResultModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCourtsForCountyByKeyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CourtsForCountyResultModel Get(County county, string requestSelectedCourtType)
        {

            Func<StateCourt, bool> whereCourtTypeClause = x => false;
            if (!string.IsNullOrEmpty(requestSelectedCourtType))
            {
                var courtType = CourtType.GetFor(requestSelectedCourtType); // checked
                whereCourtTypeClause = x => x.CourtType == courtType;
            }

            var result = new CourtsForCountyResultModel
            {
                CourtNumber = new DropDownListModel()
            };
            result.CourtNumber = new DropDownListModel
            {
                SelectedValue = new KeyValue(),
                Values = GetCourts(county, whereCourtTypeClause),
                UseId = true
            };
            return result;
        }

        private static List<KeyValue> GetCourts(County county, Func<StateCourt, bool> whereCourtTypeClause)
        {
            return GetCourtsForCountyListModel.GetCourts(county, whereCourtTypeClause)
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
            var county = _mediator.GetCounty(request.SelectedCountyKey); // checked
            return Get(county, request.SelectedCourtType);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<CourtsForCountyResultModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public string SelectedCountyKey { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(CourtType))]
            public string SelectedCourtType { get; set; }
        }
    }
}