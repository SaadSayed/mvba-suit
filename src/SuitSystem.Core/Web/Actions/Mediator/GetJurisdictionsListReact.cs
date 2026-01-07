using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetJurisdictionsListReact : RequestHandler<GetJurisdictionsListReact.Request, ReactResponseListModel<KeyAndDescriptionReactModel>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetJurisdictionsListReact(IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<KeyAndDescriptionReactModel> Get()
        {
            var items = _mediator.GetJurisdictionsForTaxCollectionThatAreActiveOrderedByContractSortName()
                .Select(x=>new KeyAndDescriptionReactModel(x))
                .ToArray();
            return items;
        }

        protected override ReactResponseListModel<KeyAndDescriptionReactModel> Handle(Request request)
        {
            var items = Get();
            return new ReactResponseListModel<KeyAndDescriptionReactModel>(items, Alert.Empty());
        }

        [TypeGen.Core.TypeAnnotations.ExportTsInterface]
        [TypeGen.Core.TypeAnnotations.TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<KeyAndDescriptionReactModel>>
        {
        }
    }
}