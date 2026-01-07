using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetJurisdictionDefaultList : RequestHandler<GetJurisdictionDefaultList.Request, ReactResponseListModel<JurisdictionDefaultListItem>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetJurisdictionDefaultList(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        
        protected override ReactResponseListModel<JurisdictionDefaultListItem> Handle(Request request)
        {
            IList<JurisdictionDefaultListItem> jurisdictions = _mediator.GetAllJurisdictions()
                .Where(x=>x.IsTaxCollectionJurisdiction)
                .Select(GetJurisdictionListItemModel)
                .ToList();
            return new ReactResponseListModel<JurisdictionDefaultListItem>(jurisdictions, Alert.Empty());
        }

        private static JurisdictionDefaultListItem GetJurisdictionListItemModel(Jurisdiction jurisdiction)
        {
            return new JurisdictionDefaultListItem
            {
                Id = jurisdiction.Key,
                JurisdictionName = jurisdiction.GetContractSortNameWithOfflineStatus(),
                Inactive = jurisdiction.Inactive
            };
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<JurisdictionDefaultListItem>>
        {
        }
    }
}