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
    public sealed class GetActiveJurisdictionsForTaxCollectionOrderedByContractSortNameListModel : RequestHandler<GetActiveJurisdictionsForTaxCollectionOrderedByContractSortNameListModel.Request, ReactResponseListModel<JurisdictionListItemAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetActiveJurisdictionsForTaxCollectionOrderedByContractSortNameListModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        protected override ReactResponseListModel<JurisdictionListItemAngularModel> Handle(Request request)
        {
            var jurisdictions = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
                .Select(GetJurisdictionListItemModel)
                .ToList();
            return new ReactResponseListModel<JurisdictionListItemAngularModel>(jurisdictions, Alert.Empty());
        }

        private static JurisdictionListItemAngularModel GetJurisdictionListItemModel(Jurisdiction x)
        {
            return new JurisdictionListItemAngularModel
            {
                Id = x.Key,
                ContractSortName = x.GetContractSortNameWithOfflineStatus()
            };
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<JurisdictionListItemAngularModel>>
        {
        }
    }
}