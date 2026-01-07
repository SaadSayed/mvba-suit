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
    public sealed class SortSubjurisdictionsAngular : RequestHandler<SortSubjurisdictionsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public SortSubjurisdictionsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Sort(Jurisdiction jurisdiction, IList<string> requestSortOrder)
        {
            jurisdiction.Subjurisdictions.NormalizeDisplayOrderNumbers();
            for (var i = 0; i < requestSortOrder.Count; i++)
            {
                var tract = jurisdiction.Subjurisdictions.FirstOrDefault(y => y.Key == requestSortOrder[i]);
                if (!(tract is null))
                {
                    tract.DisplayOrderNumber = i + 1;
                }
            }

            var alert = _mediator.SaveToSqlServer(jurisdiction);
            return alert.IsSuccess() ? Alert.Success("Subjurisdictions were successfully ordered") : alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.Id); // checked
            return Sort(jurisdiction, request.SortOrder);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeKey)]
            public string Id { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeKey), ValidationFieldLabel("Subjurisdiction")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}