using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionsForJurisdictionMultiSelectAngular : RequestHandler<GetSubjurisdictionsForJurisdictionMultiSelectAngular.Request, MultiSelectModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictionsForJurisdictionMultiSelectAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static MultiSelectModel Get(Jurisdiction jurisdiction, bool orderByContractSortName, bool activeOnly, bool clientOnly)
        {
            var subjurisdictions = jurisdiction
                .Subjurisdictions
                .Where(x => x.Active || !activeOnly)
                .Where(x => (x.IsClient && x.IsSelectForProcessing) || !clientOnly)
                .OrderBy(x => x.Active ? 0 : 1) // sort active before the others bugz: 63148
                .ThenBy(x => orderByContractSortName ? x.ContractSortName : "") // then by contract sort name if requested
                .ThenBy(x => !orderByContractSortName ? x.DisplayOrderNumber : 0) // otherwise by display order number
                .Select(x => new KeyValue
                {
                    Id = x.Id,
                    Key = x.Key,
                    Value = GetSubjurisdictionsForJurisdictionReactListItemArray.GetDisplayName(x)
                })
                .ToList();
            var model = new MultiSelectModel
            {
                Values = subjurisdictions,
                SelectedValues = subjurisdictions
            };
            return model;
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
            var (jurisdiction, _) = _mediator.TryGetJurisdictionOrAlert(request.IdOrKey); // checked

            return Get(jurisdiction, request.OrderByContractSortName, request.ActiveOnly, request.ClientOnly);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MultiSelectModel>
        {
            public Request(string jurisdictionIdOrKey, bool orderByContractSortName = false, bool activeOnly = true, bool clientOnly = true)
            {
                IdOrKey = jurisdictionIdOrKey;
                OrderByContractSortName = orderByContractSortName;
                ActiveOnly = activeOnly;
                ClientOnly = clientOnly;
            }

            [TsNotNull, NotNull, ValidationType(typeof(Jurisdiction), FieldValidationType.DomainTypeIdOrKey)]
            public string IdOrKey { get; }
            public bool OrderByContractSortName { get; }
            public bool ActiveOnly { get; }
            public bool ClientOnly { get; }
        }
    }
}