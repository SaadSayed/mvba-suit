using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class FilterCaseBasedOnActivityDateRange : RequestHandler<FilterCaseBasedOnActivityDateRange.Request, RavenBankruptcyCase>
    {
        private static RavenBankruptcyCase Filter(RavenBankruptcyCase @case, DateTime? dateFrom, DateTime? dateTo, ICollection<string> events, ICollection<string> claimants)
        {
            var matchingActivities = @case.ActivitiesWithDate.Where(x => (!events.Any() || events.Contains(x.Event)) && (!claimants.Any() || claimants.Contains(x.Claimant))).ToList();
            if (dateFrom.HasValue)
            {
                matchingActivities = matchingActivities.Where(x => x.EventDate >= dateFrom).ToList();
            }

            if (dateTo.HasValue)
            {
                matchingActivities = matchingActivities.Where(x => x.EventDate <= dateTo).ToList();
            }

            return matchingActivities.Any() ? @case : null;
        }

        protected override RavenBankruptcyCase Handle(Request request)
        {
            return Filter(request.Case, request.DateFrom, request.DateTo, request.Events, request.Claimants);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyCase>
        {
            public Request(RavenBankruptcyCase @case, DateTime? dateFrom, DateTime? dateTo, ICollection<string> events, ICollection<string> claimants)
            {
                Case = @case;
                DateFrom = dateFrom;
                DateTo = dateTo;
                Events = events;
                Claimants = claimants;
            }

            public RavenBankruptcyCase Case { get; }
            public DateTime? DateFrom { get; }
            public DateTime? DateTo { get; }
            public ICollection<string> Events { get; }
            public ICollection<string> Claimants { get; }
        }
    }
}