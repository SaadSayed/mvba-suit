using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListSubjurisdictionsAngular : RequestHandler<ListSubjurisdictionsAngular.Request, ListModel<SubjurisdictionListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListSubjurisdictionsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<SubjurisdictionListItemModel> Edit(string key)
        {
            var jurisdiction = _mediator.GetJurisdiction(key);
            var items = jurisdiction.ActiveSubjurisdictions
                .Where(x => x.Active)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(x => GetSubjurisdictionListItemModel(key, x))
                .ToList();
            return new ListModel<SubjurisdictionListItemModel>(items)
            {
                Name = jurisdiction.ContractSortName,
                IsDeactivated = jurisdiction.Inactive
            };
        }

        private static SubjurisdictionListItemModel GetSubjurisdictionListItemModel(string key, Subjurisdiction x)
        {
            return new SubjurisdictionListItemModel
            {
                SubjurisdictionId = x.Id,
                Id = x.Key,
                JurisdictionKey = key,
                DisplayOrderNumber = x.DisplayOrderNumber,
                SubjurisdictionCode = x.SubjurisdictionCode,
                ContractSortName = x.ContractSortName
            };
        }

        protected override ListModel<SubjurisdictionListItemModel> Handle(Request request)
        {
            return Edit(request.JurisdictionKey);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<SubjurisdictionListItemModel>>
        {
            public Request(string jurisdictionKey)
            {
                JurisdictionKey = jurisdictionKey;
            }

            public string JurisdictionKey { get; }
        }
    }
}