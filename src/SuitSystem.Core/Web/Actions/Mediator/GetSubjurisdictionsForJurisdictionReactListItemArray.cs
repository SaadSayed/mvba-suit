using System;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictionsForJurisdictionReactListItemArray : RequestHandler<GetSubjurisdictionsForJurisdictionReactListItemArray.Request, ReactListItem[]>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetSubjurisdictionsForJurisdictionReactListItemArray(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static ReactListItem[] Get(Jurisdiction jurisdiction, bool orderByContractSortName, bool activeOnly, bool clientOnly)
        {
            var values = jurisdiction.Subjurisdictions
                .Where(x => x.Active || !activeOnly)
                .Where(x => (x.IsClient && x.IsSelectForProcessing) || !clientOnly)
                .OrderBy(x => x.Active ? 0 : 1) // sort active before the others bugz: 63148
                .ThenBy(x => orderByContractSortName ? x.ContractSortName : "") // then by contract sort name if requested
                .ThenBy(x => !orderByContractSortName ? x.DisplayOrderNumber : 0) // otherwise by display order number
                .Select(GetItem)
                .ToArray();
            return values;
        }

        private static ReactListItem GetItem(Subjurisdiction x)
        {
            return new ReactListItem
            {
                Label = GetDisplayName(x),
                Id = x.Key
            };
        }

        public static string GetDisplayName(Subjurisdiction x)
        {
            return x.ContractSortName + (x.Active ? "" : " (inactive)") + (x.IsClient ? "" : " (Non-Client)");
        }

        protected override ReactListItem[] Handle(Request request)
        {
            var jurisdiction = request.Jurisdiction;
            if (jurisdiction is null)
            {
                jurisdiction = _mediator.TryGetJurisdiction(request.JurisdictionKey);
                if (jurisdiction is null)
                {
                    return Array.Empty<ReactListItem>();
                }
            }
            return Get(jurisdiction, request.OrderByContractSortName, request.ActiveOnly, request.ClientOnly);
        }

        [TypeGen.Core.TypeAnnotations.ExportTsInterface]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactListItem[]>
        {
            public Request(Jurisdiction jurisdiction, bool orderByContractSortName = false, bool activeOnly = true, bool clientOnly = true)
            {
                Jurisdiction = jurisdiction;
                OrderByContractSortName = orderByContractSortName;
                ActiveOnly = activeOnly;
                ClientOnly = clientOnly;
            }
            public Request(string jurisdictionKey, bool orderByContractSortName = false, bool activeOnly = true, bool clientOnly = true)
            {
                JurisdictionKey = jurisdictionKey;
                OrderByContractSortName = orderByContractSortName;
                ActiveOnly = activeOnly;
                ClientOnly = clientOnly;
            }

            [CanBeNull]
            public string JurisdictionKey { get; set; }

            [CanBeNull]
            public Jurisdiction Jurisdiction { get; }
            public bool OrderByContractSortName { get; }
            public bool ActiveOnly { get; }
            public bool ClientOnly { get; }
        }
    }
}