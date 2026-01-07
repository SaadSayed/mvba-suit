using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Comparers;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetCourtsForCounty : RequestHandler<GetCourtsForCounty.Request, CountyCourts>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCourtsForCounty(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CountyCourts Get(County county, CourtType courtType)
        {
            Func<StateCourt, bool> whereCourtTypeClause = x => false;
            if (!(courtType is null))
            {
                whereCourtTypeClause = x => x.CourtType == courtType;
            }

            var countyCourts = new CountyCourts
            {
                Courts = county.Courts
                    .Where(whereCourtTypeClause)
                    .WhereActiveOrInUse()
                    .Where(x => x.ShouldShowOnNonCourtListOrEditPage())
                    .Select(GetCourtModel)
                    .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer())
                    .ToList()
            };
            return countyCourts;
        }

        private static CourtModel GetCourtModel(StateCourt x)
        {
            return new CourtModel
            {
                Id = x.Id,
                CourtNumber = x.CourtNumber
            };
        }

        protected override CountyCourts Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CountyCourts
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.CountyId); // checked

            CourtType courtType = null;
            if (!string.IsNullOrEmpty(request.CourtType))
            {
                courtType = CourtType.GetFor(request.CourtType); // checked
            }

            return Get(county, courtType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CountyCourts>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string CountyId { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(CourtType))]
            public string CourtType { get; set; }
        }
    }
}