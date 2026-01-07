using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsForCounties : RequestHandler<GetJurisdictionsForCounties.Request, IEnumerable<KeyValue>>
    {
        private static IEnumerable<KeyValue> Get(IEnumerable<Jurisdiction> allJurisdictions, IEnumerable<int> existingJurisdictionIds, IEnumerable<County> selectedCounties)
        {
            return allJurisdictions
                .Where(x => selectedCounties.Contains(x.County))
                .OrderBy(x => x.County.Name)
                .ThenBy(x => x.DisplayOrderNumber)
                .Select(x =>
                {
                    var contains = existingJurisdictionIds.Contains(x.Id);
                    return new KeyValue
                    {
                        Key = x.Key,
                        Value = x.County.Name + " - " + x.ContractSortName,
                        Selected = contains,
                        Disabled = contains
                    };
                });
        }

        protected override IEnumerable<KeyValue> Handle(Request request)
        {
            return Get(request.AllJurisdictions, request.ExistingJurisdictionIds, request.SelectedCounties);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<KeyValue>>
        {
            public Request(IEnumerable<Jurisdiction> allJurisdictions, IEnumerable<int> existingJurisdictionIds, IEnumerable<County> selectedCounties)
            {
                AllJurisdictions = allJurisdictions;
                ExistingJurisdictionIds = existingJurisdictionIds;
                SelectedCounties = selectedCounties;
            }

            public IEnumerable<Jurisdiction> AllJurisdictions { get; }
            public IEnumerable<int> ExistingJurisdictionIds { get; }
            public IEnumerable<County> SelectedCounties { get; }
        }
    }
}