using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateTractFromBatchPropertyAccount : RequestHandler<PopulateTractFromBatchPropertyAccount.Request, SuitCaseTractModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateTractFromBatchPropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseTractModel2 Populate(Request request)
        {
            var enterprisePropertyAccount = _mediator.GetEnterprisePropertyAccount(request.EnterprisePropertyAccountId); // checked
            var @case = _mediator.GetSuitCase(request.CaseIdOrKey); // checked

            if (@case.Tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).Any(x => x.EnterprisePropertyAccountId == request.EnterprisePropertyAccountId))
            {
                return new SuitCaseTractModel2
                {
                    Alert = Alert.Failure(PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular.ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase)
                };
            }

            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            var model = _mediator.Send(new ConvertToSuitCaseTractModel.Request(@case, user, enterprisePropertyAccount)).Result;
            model.Alert = Alert.Success("Populated the account from the batch. Click Save to add the tract to Case.");
            return model;
        }

        protected override SuitCaseTractModel2 Handle(Request request)
        {
            return Populate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseTractModel2>
        {
            public Request(string caseIdOrKey, string enterprisePropertyAccountId)
            {
                CaseIdOrKey = caseIdOrKey;
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
            }

            public string CaseIdOrKey { get; set; }
            public string EnterprisePropertyAccountId { get; set; }
        }
    }
}