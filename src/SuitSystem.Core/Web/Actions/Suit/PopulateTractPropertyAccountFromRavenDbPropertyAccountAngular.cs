using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular : RequestHandler<PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular.Request, BankruptcyPropertyAccountAngularModel>
    {
        public const string ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase = "The property account you selected is already in this Case.";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateTractPropertyAccountFromRavenDbPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyPropertyAccountAngularModel Populate(Tract tract, string checkedEnterprisePropertyAccountId)
        {

            if (tract.Case.Tracts.SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x)).Any(x => x.EnterprisePropertyAccountId == checkedEnterprisePropertyAccountId))
            {
                return new BankruptcyPropertyAccountAngularModel
                {
                    Alert = Alert.Failure(ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase)
                };
            }

            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            var enterprisePropertyAccount = _mediator.GetEnterprisePropertyAccount(checkedEnterprisePropertyAccountId);
            var model = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(tract, user, enterprisePropertyAccount)).Result;
            model.Alert = Alert.Success("Populated the account. Click Save to add the account to tract.");
            return model;
        }

        protected override BankruptcyPropertyAccountAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new BankruptcyPropertyAccountAngularModel
                {
                    Alert = alert
                };
            }

            var tract = _mediator.GetTract(request.TractId); // checked

            return Populate(tract, request.EnterprisePropertyAccountId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Tract))]
            public string TractId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
        }
    }
}