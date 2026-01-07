using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyPropertyAccountFromBatchPropertyAccountAngular : RequestHandler<PopulateBankruptcyPropertyAccountFromBatchPropertyAccountAngular.Request, BankruptcyPropertyAccountAngularModel>
    {
        public const string ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase = "The property account you selected is already in this Case.";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateBankruptcyPropertyAccountFromBatchPropertyAccountAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyPropertyAccountAngularModel Populate(EnterprisePropertyAccount enterprisePropertyAccount, BankruptcyTract bankruptcyTract)
        {

            if (bankruptcyTract.BankruptcyCase.BankruptcyTracts.SelectMany(x => x.BankruptcyPropertyAccounts.Where(y => !y.Inactive)).Any(x => x.EnterprisePropertyAccountId == enterprisePropertyAccount.EnterprisePropertyAccountId))
            {
                return new BankruptcyPropertyAccountAngularModel
                {
                    Alert = Alert.Failure(ErrorThePropertyAccountYouSelectedIsAlreadyInThisCase)
                };
            }

            var user = _mediator.Send(new GetCurrentUser.Request()).Result;
            var model = _mediator.Send(new ConvertToPropertyAccountAngularModel.Request(bankruptcyTract, user, enterprisePropertyAccount)).Result;
            model.Alert = Alert.Success("Populated the account from the batch. Click Save to add the account to bankruptcy tract.");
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

            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(request.EnterprisePropertyAccountId); // checked
            var bankruptcyTract = _mediator.GetBankruptcyTract(request.TractId); // checked

            return Populate(enterprisePropertyAccount, bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccountAngularModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string TractId { get; set; } = "";
        }
    }
}