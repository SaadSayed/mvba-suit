using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class GetSubjurisdictions : RequestHandler<GetSubjurisdictions.Request, List<KeyValue>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetSubjurisdictions(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private List<KeyValue> Get(SubstantialListRequestModel substantialListRequestModel)
        {
            var key = substantialListRequestModel.Jurisdiction.SelectedValue?.Key;
            return _mediator.GetSubjurisdictionsInJurisdictionOrderedByContractSortName(key).ThatAreActiveClients().Select(x => new KeyValue(x.Key, x.ContractSortName)).ToList();
        }

        protected override List<KeyValue> Handle(Request request)
        {
            return Get(request.Model);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<List<KeyValue>>
        {
            public Request(SubstantialListRequestModel model)
            {
                Model = model;
            }

            public SubstantialListRequestModel Model { get; }
        }
    }
}