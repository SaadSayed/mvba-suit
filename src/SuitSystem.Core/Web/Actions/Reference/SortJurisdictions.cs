using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class SortJurisdictions : RequestHandler<SortJurisdictions.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SortJurisdictions(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Sort(County county, IReadOnlyList<string> requestSortOrder)
        {
            county.CollectableJurisdictions.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < requestSortOrder.Count; i++)
            {
                var jurisdiction = county.CollectableJurisdictions.FirstOrDefault(y => y.Key == requestSortOrder[i]);
                if (!(jurisdiction is null))
                {
                    jurisdiction.DisplayOrderNumber = i + 1;
                    _mediator.SaveToSqlServer(jurisdiction);
                }
            }

            var alert = _mediator.SaveToSqlServer(county);
            return alert.IsSuccess() ? Alert.Success("Jurisdictions were successfully ordered") : Alert.Failure(alert.Text);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var county = _mediator.GetCounty(request.Id); // checked

            var jurisdictionKeys = new List<string>();
            foreach (var keyOrId in request.SortOrder)
            {
                var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(keyOrId); // checked
                jurisdictionKeys.Add(jurisdiction.Key);
            }
            return Sort(county, jurisdictionKeys);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}