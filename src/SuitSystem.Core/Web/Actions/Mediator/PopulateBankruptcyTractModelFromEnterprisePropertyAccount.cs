using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyTractModelFromEnterprisePropertyAccount : RequestHandler<PopulateBankruptcyTractModelFromEnterprisePropertyAccount.Request, BankruptcyCaseTractModel2>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyTractModelFromEnterprisePropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyCaseTractModel2 Populate(BankruptcyCase bankruptcyCase, string requestEnterprisePropertyAccountId)
        {
           
            if (bankruptcyCase.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts.Where(y => !y.Inactive)).Any(x => x.EnterprisePropertyAccountId == requestEnterprisePropertyAccountId))
            {
                return new BankruptcyCaseTractModel2
                {
                    Alert = Alert.Failure(PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular.ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase)
                };
            }

            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(requestEnterprisePropertyAccountId);
            if (enterprisePropertyAccount is null)
            {
                return new BankruptcyCaseTractModel2
                {
                    Alert = Alert.Failure("Could not find enterprise property account " + requestEnterprisePropertyAccountId)
                };
            }
            var model = _mediator.Send(new ConvertToBankruptcyCaseTractModel2.Request(bankruptcyCase, user, enterprisePropertyAccount)).Result;
            model.Alert = Alert.Success("Populated the account from the batch. Click Save to add the tract to Case.");
            return model;
        }

        protected override BankruptcyCaseTractModel2 Handle(Request request)
        {
            return Populate(request.Case, request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyCaseTractModel2>
        {
            public Request(BankruptcyCase bankruptcyCase, string enterprisePropertyAccountId)
            {
                Case = bankruptcyCase;
                EnterprisePropertyAccountId = enterprisePropertyAccountId;
            }

            public BankruptcyCase Case { get; }
            public string EnterprisePropertyAccountId { get; }
        }
    }
}