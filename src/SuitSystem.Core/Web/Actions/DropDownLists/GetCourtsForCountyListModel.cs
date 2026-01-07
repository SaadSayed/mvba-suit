using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCourtsForCountyListModel : RequestHandler<GetCourtsForCountyListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCourtsForCountyListModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static ListItem GetItem(StateCourt x)
        {
            if (x is null)
            {
                return new ListItem();
            }

            return new ListItem(x.Id, x.CourtNumber);
        }

        public static IEnumerable<StateCourt> GetCourts(County county, Func<StateCourt, bool> whereCourtTypeClause)
        {
            return county.Courts
                .Where(whereCourtTypeClause)
                .WhereActiveOrInUse()
                .Where(x => x.ShouldShowOnNonCourtListOrEditPage())
                .OrderBy(x => x.CourtNumber, new OrdinalNumberComparer())
                .ToList();
        }

        protected override ListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel
                {
                    Alert = alert
                };
            }
            var county = _mediator.GetCounty(request.SelectedCountyKey); // checked
            Func<StateCourt, bool> whereCourtTypeClause = x => false;
            if (!string.IsNullOrEmpty(request.SelectedCourtType))
            {
                var courtType = CourtType.GetFor(request.SelectedCourtType); // checked
                whereCourtTypeClause = x => x.CourtType == courtType;
            }

            var courts = GetCourts(county, whereCourtTypeClause);

            var listModel = new ListModel(courts.Select(GetItem));
            return listModel;
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public string SelectedCountyKey { get; set; } = "";
            [TsNull, CanBeNull, ValidationType(typeof(CourtType))]
            public string SelectedCourtType { get; set; }
        }
    }
}