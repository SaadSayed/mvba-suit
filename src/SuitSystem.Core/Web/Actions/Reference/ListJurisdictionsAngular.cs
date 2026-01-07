using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListJurisdictionsAngular : RequestHandler<ListJurisdictionsAngular.Request, ListModel<JurisdictionListItemAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListJurisdictionsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<JurisdictionListItemAngularModel> List(bool includeInactive)
        {
            var allJurisdictions = _mediator.GetAllJurisdictions();
            if (!includeInactive)
            {
                allJurisdictions = allJurisdictions.Where(x => !x.Inactive).ToList();
            }

            var jurisdictions = allJurisdictions
                .Select(GetJurisdictionListItemModel)
                .ToList();
            return new ListModel<JurisdictionListItemAngularModel>(jurisdictions);
        }

        private static JurisdictionListItemAngularModel GetJurisdictionListItemModel(Jurisdiction x)
        {
            return new JurisdictionListItemAngularModel
            {
                Id = x.Id.ToString(),
                JurisdictionCode = x.JurisdictionCode,
                ContractSortName = x.ContractSortName,
                Inactive = x.Inactive
            };
        }

        protected override ListModel<JurisdictionListItemAngularModel> Handle(Request request)
        {
            return List(request.IncludeInactive);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<JurisdictionListItemAngularModel>>
        {
            public Request(bool includeInactive = false)
            {
                IncludeInactive = includeInactive;
            }

            public bool IncludeInactive { get; }
        }
    }
}